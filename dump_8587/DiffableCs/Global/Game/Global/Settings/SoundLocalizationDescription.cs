namespace Game.Global.Settings;

public class SoundLocalizationDescription : EnumItem
{
	private const string _russianLanguageCode = "ru"; //Field offset: 0x0
	private static readonly Enum<SoundLocalizationDescription> _enum; //Field offset: 0x0
	public static readonly SoundLocalizationDescription English; //Field offset: 0x8
	public static readonly SoundLocalizationDescription Russian; //Field offset: 0x10

	public static ReadOnlyEnum<SoundLocalizationDescription> Enum
	{
		 get { } //Length: 78
	}

	private static SoundLocalizationDescription() { }

	private SoundLocalizationDescription(string id) { }

	public static SoundLocalizationDescription FromLocaleOrDefault(Locale locale) { }

	public static ReadOnlyEnum<SoundLocalizationDescription> get_Enum() { }

	private static bool IsRussian(Locale locale) { }

}

