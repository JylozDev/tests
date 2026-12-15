namespace Models.ReferencesProject.Descriptions;

public static class BoltCutterDescriptions
{
	private static readonly Enum<BoltCutterDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BoltCutterDescription <Consumable>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BoltCutterDescription <NotConsumable>k__BackingField; //Field offset: 0x10

	public static BoltCutterDescription Consumable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BoltCutterDescription> Enum
	{
		 get { } //Length: 78
	}

	public static BoltCutterDescription NotConsumable
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static BoltCutterDescriptions() { }

	[CompilerGenerated]
	public static BoltCutterDescription get_Consumable() { }

	public static ReadOnlyEnum<BoltCutterDescription> get_Enum() { }

	[CompilerGenerated]
	public static BoltCutterDescription get_NotConsumable() { }

	private static BoltCutterDescription New(string id, bool isConsumable) { }

}

