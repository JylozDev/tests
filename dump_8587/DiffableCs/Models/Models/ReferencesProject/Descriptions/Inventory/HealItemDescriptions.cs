namespace Models.ReferencesProject.Descriptions.Inventory;

public static class HealItemDescriptions
{
	private static readonly Enum<HealItemDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HealItemDescription <PainkillerUncommon>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly HealItemDescription <PainkillerEpic>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly HealItemDescription <AfakUncommon>k__BackingField; //Field offset: 0x18

	public static HealItemDescription AfakUncommon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<HealItemDescription> Enum
	{
		 get { } //Length: 78
	}

	public static HealItemDescription PainkillerEpic
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static HealItemDescription PainkillerUncommon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static HealItemDescriptions() { }

	[CompilerGenerated]
	public static HealItemDescription get_AfakUncommon() { }

	public static ReadOnlyEnum<HealItemDescription> get_Enum() { }

	[CompilerGenerated]
	public static HealItemDescription get_PainkillerEpic() { }

	[CompilerGenerated]
	public static HealItemDescription get_PainkillerUncommon() { }

	private static HealItemDescription New(string id, int health) { }

}

