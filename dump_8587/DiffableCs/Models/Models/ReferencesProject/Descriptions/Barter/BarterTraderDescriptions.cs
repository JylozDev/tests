namespace Models.ReferencesProject.Descriptions.Barter;

public static class BarterTraderDescriptions
{
	private static readonly Enum<BarterTraderDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BarterTraderDescription <Default>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BarterTraderDescription <City>k__BackingField; //Field offset: 0x10

	public static BarterTraderDescription City
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BarterTraderDescription Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BarterTraderDescription> Enum
	{
		 get { } //Length: 78
	}

	private static BarterTraderDescriptions() { }

	[CompilerGenerated]
	public static BarterTraderDescription get_City() { }

	[CompilerGenerated]
	public static BarterTraderDescription get_Default() { }

	public static ReadOnlyEnum<BarterTraderDescription> get_Enum() { }

	private static BarterTraderDescription New(string id, IReadOnlyList<BarterRecipeDescription> recipes) { }

}

