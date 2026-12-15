namespace Models.References.HoldingCell;

[BinarySerializable]
public class HoldingCellEntityDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HoldingCellDescription <Description>k__BackingField; //Field offset: 0x28

	public HoldingCellDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HoldingCellEntityDescription(string id, int index, int entityId, HoldingCellDescription description) { }

	[CompilerGenerated]
	public HoldingCellDescription get_Description() { }

	[CompilerGenerated]
	public int get_EntityId() { }

}

