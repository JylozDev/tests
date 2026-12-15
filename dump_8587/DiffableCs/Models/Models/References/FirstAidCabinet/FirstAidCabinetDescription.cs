namespace Models.References.FirstAidCabinet;

[BinarySerializable]
public class FirstAidCabinetDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x40

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FirstAidCabinetDescription(string id, int index, CollidersDescription colliders, Func<InventoryItemDescription> inventoryItemFunc, Vector3 interactPoint, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public InventoryItemDescription GetInventoryItem() { }

}

