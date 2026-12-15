using FortRise;

namespace TFModFortRiseVariantNight
{
  public class TFModFortRiseVariantNightSettings : ModuleSettings
  {
    public override void Create(ISettingsCreate settings)
    {
      settings.CreateOnOff("Variant activated even \n\nwhen variant is not selected", activated, (x) => activated = x);
      settings.CreateNumber("Darkness (%)", darkness, (x) => darkness = x, 50, 100);
      settings.CreateNumber("Archer light (pixels)", archerLight, (x) => archerLight = x, 15, 80);
      settings.CreateOnOff("Torches and lanterns", torches, (x) => torches = x);
      settings.CreateOnOff("Dark background", darkBackground, (x) => darkBackground = x);
      settings.CreateOnOff("Arrow trails", arrowTrails, (x) => arrowTrails = x);
    }

    public bool activated { get; set; } = false;

    // 97 % : on distingue encore le decor pres d'une lumiere, pas au-dela. L'orbe noire
    // du jeu monte a 100 %.
    public int darkness { get; set; } = 97;

    // Le jeu donne 50 a l'archer. Un peu moins, pour que le cercle soit un vrai cercle.
    public int archerLight { get; set; } = 40;

    public bool torches { get; set; } = true;

    public bool arrowTrails { get; set; } = true;

    // Le fond de la tour (ciel, decor lointain) passe lui aussi dans l'eclairage du jeu.
    // Eteint, il reste allume comme avant, quelle que soit l'obscurite.
    public bool darkBackground { get; set; } = true;
  }
}
