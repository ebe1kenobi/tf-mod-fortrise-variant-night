using FortRise;

namespace TFModFortRiseVariantNight
{
  public class Variants : IRegisterable
  {
    public static IVariantEntry Night = null!;

    /// <summary>Le libelle de la case, seul repere fiable pour la reconnaitre.</summary>
    public const string TITLE = "Night";

    public static void Register(IModContent content, IModRegistry registry)
    {
      Night = registry.Variants.RegisterVariant(TITLE, new()
      {
        Header = "EBE1 MODS",
        Title = TITLE,
        Flags = CustomVariantFlags.None,
        Icon = TextureRegistry.Icon
      });
    }
  }
}
