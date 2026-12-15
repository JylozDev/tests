namespace Models.References.CashLootNode;

[BinarySerializable]
public class LocationCashLootNodeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsLongRange>k__BackingField; //Field offset: 0x48

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public bool IsLongRange
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationCashLootNodeDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, bool isLongRange) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public bool get_IsLongRange() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

