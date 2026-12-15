namespace Models.ReferencesProject.Descriptions.Steam;

public static class SteamCurrencyDescriptions
{
	private static readonly Enum<SteamCurrencyDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SteamCurrencyDescription <Usd>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly SteamCurrencyDescription <Rub>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<SteamCurrencyDescription> Enum
	{
		 get { } //Length: 78
	}

	public static SteamCurrencyDescription Rub
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static SteamCurrencyDescription Usd
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static SteamCurrencyDescriptions() { }

	public static ReadOnlyEnum<SteamCurrencyDescription> get_Enum() { }

	[CompilerGenerated]
	public static SteamCurrencyDescription get_Rub() { }

	[CompilerGenerated]
	public static SteamCurrencyDescription get_Usd() { }

	private static SteamCurrencyDescription New(string id, int amountStep = 1) { }

}

