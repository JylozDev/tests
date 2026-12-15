namespace Models.ReferencesProject.Descriptions.Cargo;

public static class CargoExchangerDescriptions
{
	private static readonly Enum<CargoExchangerDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CargoExchangerDescription <City>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly CargoExchangerDescription <Settlement>k__BackingField; //Field offset: 0x10

	public static CargoExchangerDescription City
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<CargoExchangerDescription> Enum
	{
		 get { } //Length: 78
	}

	public static CargoExchangerDescription Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static CargoExchangerDescriptions() { }

	[CompilerGenerated]
	public static CargoExchangerDescription get_City() { }

	public static ReadOnlyEnum<CargoExchangerDescription> get_Enum() { }

	[CompilerGenerated]
	public static CargoExchangerDescription get_Settlement() { }

	private static CargoExchangerDescription New(string id, bool isSettlementLocked) { }

}

