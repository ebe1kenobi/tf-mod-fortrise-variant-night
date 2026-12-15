using System;
using System.Xml;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseVariantNight
{
  /// <summary>
  /// La nuit : le niveau plonge dans le noir, chaque archer n'eclaire qu'un cercle
  /// autour de lui, et les fleches en vol s'embrasent et laissent une trainee de braises.
  ///
  /// Tout passe par l'eclairage du jeu, qui existe deja : un calque de lumiere que le jeu
  /// assombrit selon la tour (<c>LightingLayer.TargetAlpha</c>) et que chaque source
  /// (<c>GameTags.LightSource</c>) troue d'un halo. L'orbe noire pousse cette opacite a 1
  /// le temps de son effet puis la rend : elle continue de marcher par-dessus la nuit.
  ///
  /// Le jeu fait deja de l'archer une source de 50 pixels, qu'il eteint quand il
  /// s'accroupit : se cacher dans le noir reste possible, et c'est le coeur du jeu ici.
  /// </summary>
  public class NightRules : IHookable
  {
    // Une fleche plantee garde une lueur de braise, pour qu'on retrouve ses fleches.
    private const float StuckGlow = 9f;
    private const float FlyingGlow = 26f;
    private const int EmberEvery = 3;

    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredConstructor(typeof(Level), [typeof(Session), typeof(XmlElement)]),
          postfix: new HarmonyMethod(Level_ctor_patch)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Level), nameof(Level.Begin)),
          postfix: new HarmonyMethod(Level_Begin_patch)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Player), nameof(Player.Added)),
          postfix: new HarmonyMethod(Player_Added_patch)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Arrow), nameof(Arrow.Update)),
          postfix: new HarmonyMethod(Arrow_Update_patch)
      );
    }

    /// <summary>
    /// La nuit ne tombe que sur une manche de versus : Quest, Dark World et Trials ont
    /// leur propre obscurite, ecrite pour eux.
    /// </summary>
    internal static bool Night(Level level)
    {
      try
      {
        MatchSettings settings = level?.Session?.MatchSettings;
        return settings != null
            && settings.Mode != Modes.Quest
            && settings.Mode != Modes.DarkWorld
            && settings.Mode != Modes.Trials
            && TFModFortRiseVariantNightModule.Activated(settings);
      }
      catch (Exception)
      {
        return false;
      }
    }

    public static void Level_ctor_patch(Level __instance)
    {
      if (!Night(__instance))
      {
        return;
      }

      // L'opacite est lue sur le theme a la construction, puis appliquee au premier
      // Begin du calque : la poser ici suffit pour que la manche s'ouvre deja dans le noir.
      float darkness = TFModFortRiseVariantNightModule.Settings.darkness / 100f;
      __instance.LightingLayer.TargetAlpha = Math.Max(__instance.LightingLayer.TargetAlpha, darkness);
    }

    /// <summary>
    /// Les lanternes et torches de la tour, eteintes si on le demande. Au Begin du
    /// niveau : c'est la qu'elles sont toutes posees. Seul le halo disparait, l'objet
    /// reste - et une lanterne qu'on brise tombe toujours.
    /// </summary>
    public static void Level_Begin_patch(Level __instance)
    {
      if (!Night(__instance) || TFModFortRiseVariantNightModule.Settings.torches)
      {
        return;
      }

      try
      {
        foreach (Entity e in __instance[GameTags.LightSource])
        {
          if (e is Player || e is Arrow || e is Ember || !(e is LevelEntity le))
          {
            continue;
          }

          string name = e.GetType().Name;
          if (name.Contains("Torch") || name.Contains("Lantern") || name.Contains("Crystal")
              || name.Contains("Mushroom") || name.Contains("Candle"))
          {
            le.LightVisible = false;
          }
        }
      }
      catch (Exception e)
      {
        Logger.Info("[Night] torches : " + e.Message);
      }
    }

    public static void Player_Added_patch(Player __instance)
    {
      if (Night(__instance.Level))
      {
        __instance.LightRadius = TFModFortRiseVariantNightModule.Settings.archerLight;
      }
    }

    public static void Arrow_Update_patch(Arrow __instance)
    {
      Arrow arrow = __instance;
      Level level = arrow.Level;
      if (level == null || !Night(level))
      {
        return;
      }

      bool flying = arrow.State == Arrow.ArrowStates.Shooting
          || arrow.State == Arrow.ArrowStates.Drilling
          || arrow.State == Arrow.ArrowStates.Gravity;

      arrow.LightVisible = true;
      if (flying)
      {
        arrow.LightRadius = FlyingGlow;
        if (TFModFortRiseVariantNightModule.Settings.arrowTrails && level.OnInterval(EmberEvery))
        {
          // La braise part de la queue de la fleche, pas de sa pointe.
          level.Add(new Ember(arrow.Position - Calc.AngleToVector(arrow.Direction, 5f)));
        }
      }
      else
      {
        arrow.LightRadius = Calc.Approach(arrow.LightRadius, StuckGlow, 0.5f * Engine.TimeMult);
      }
    }
  }
}
