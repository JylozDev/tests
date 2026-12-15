namespace Models.References.BuilderLoot;

[BinarySerializable]
public class BuilderLootDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <MaxInventoryPagesCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxCargoInventoryPagesCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Height>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x30

	public float Height
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCargoInventoryPagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxInventoryPagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BuilderLootDescription(string id, int index, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public float get_Height() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public int get_MaxCargoInventoryPagesCount() { }

	[CompilerGenerated]
	public int get_MaxInventoryPagesCount() { }

}

