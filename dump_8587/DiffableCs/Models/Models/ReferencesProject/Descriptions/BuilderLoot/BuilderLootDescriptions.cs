namespace Models.ReferencesProject.Descriptions.BuilderLoot;

public static class BuilderLootDescriptions
{
	private static readonly Enum<BuilderLootDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BuilderLootDescription <BuildingLoot>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BuilderLootDescription <PlotLoot>k__BackingField; //Field offset: 0x10

	public static BuilderLootDescription BuildingLoot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BuilderLootDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BuilderLootDescription PlotLoot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BuilderLootDescriptions() { }

	[CompilerGenerated]
	public static BuilderLootDescription get_BuildingLoot() { }

	public static ReadOnlyEnum<BuilderLootDescription> get_Enum() { }

	[CompilerGenerated]
	public static BuilderLootDescription get_PlotLoot() { }

	private static BuilderLootDescription New(string id, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription) { }

}

