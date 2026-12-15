using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseVariantNight
{
  /// <summary>
  /// Une braise laissee par une fleche en vol : un point orange et un halo de lumiere
  /// qui retrecit en une demi-seconde. Une file de braises dessine le trajet dans le
  /// noir - on voit d'ou le tir est parti un instant apres qu'il est passe.
  /// </summary>
  internal class Ember : LevelEntity
  {
    private const float LifeFrames = 30f;
    private const float StartRadius = 16f;

    private float life = LifeFrames;
    private readonly Vector2 drift;

    public Ember(Vector2 position) : base(position)
    {
      Tag(GameTags.LightSource);
      LightVisible = true;
      LightRadius = StartRadius;
      ScreenWrap = true;
      Depth = -90;
      drift = new Vector2(Calc.Random.Range(-0.15f, 0.3f), Calc.Random.Range(-0.35f, 0.2f));
    }

    public override void Update()
    {
      base.Update();
      life -= Engine.TimeMult;
      if (life <= 0f)
      {
        RemoveSelf();
        return;
      }

      float t = life / LifeFrames;
      LightRadius = StartRadius * t;
      Position += drift * Engine.TimeMult;
    }

    public override void DoWrapRender()
    {
      float t = life / LifeFrames;
      Color hot = Color.Lerp(new Color(200, 40, 16), new Color(255, 214, 96), t);
      Draw.Rect((float)System.Math.Floor(X), (float)System.Math.Floor(Y), 1f, 1f, hot * t);
    }
  }
}
