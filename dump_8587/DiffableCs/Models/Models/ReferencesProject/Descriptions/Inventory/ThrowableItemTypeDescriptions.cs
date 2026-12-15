namespace Models.ReferencesProject.Descriptions.Inventory;

public static class ThrowableItemTypeDescriptions
{
	private static readonly Enum<ThrowableItemTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ThrowableItemTypeDescription <Grenade>k__BackingField; //Field offset: 0x8

	public static ReadOnlyEnum<ThrowableItemTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static ThrowableItemTypeDescription Grenade
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ThrowableItemTypeDescriptions() { }

	public static ReadOnlyEnum<ThrowableItemTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static ThrowableItemTypeDescription get_Grenade() { }

	private static ThrowableItemTypeDescription New(string id, long cooldown) { }

}

