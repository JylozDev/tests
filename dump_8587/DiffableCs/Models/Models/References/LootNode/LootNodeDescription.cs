namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsLocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CompletelyLootedCumulativePoints>k__BackingField; //Field offset: 0x24

	public int CompletelyLootedCumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeDescription(string id, int index, bool isLocked, int completelyLootedCumulativePoints) { }

	[CompilerGenerated]
	public int get_CompletelyLootedCumulativePoints() { }

	[CompilerGenerated]
	public bool get_IsLocked() { }

}

