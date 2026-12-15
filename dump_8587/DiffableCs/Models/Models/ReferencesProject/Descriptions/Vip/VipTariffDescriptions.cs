namespace Models.ReferencesProject.Descriptions.Vip;

public static class VipTariffDescriptions
{
	private static readonly Enum<VipTariffDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VipTariffDescription <OneDay>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VipTariffDescription <ThreeDays>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly VipTariffDescription <SevenDays>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly VipTariffDescription <FourteenDays>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly VipTariffDescription <ThirtyDays>k__BackingField; //Field offset: 0x28

	public static ReadOnlyEnum<VipTariffDescription> Enum
	{
		 get { } //Length: 78
	}

	public static VipTariffDescription FourteenDays
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VipTariffDescription OneDay
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VipTariffDescription SevenDays
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VipTariffDescription ThirtyDays
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VipTariffDescription ThreeDays
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static VipTariffDescriptions() { }

	public static ReadOnlyEnum<VipTariffDescription> get_Enum() { }

	[CompilerGenerated]
	public static VipTariffDescription get_FourteenDays() { }

	[CompilerGenerated]
	public static VipTariffDescription get_OneDay() { }

	[CompilerGenerated]
	public static VipTariffDescription get_SevenDays() { }

	[CompilerGenerated]
	public static VipTariffDescription get_ThirtyDays() { }

	[CompilerGenerated]
	public static VipTariffDescription get_ThreeDays() { }

	private static VipTariffDescription New(string id, long durationMs, int cryptoCoinsPrice) { }

}

