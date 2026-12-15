namespace Models.References.Storage;

[BinarySerializable]
public class StorageDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <BreachWithoutKey>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly long <BreachTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <LootSpawnPoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<InventoryCellsSizeDescription> <InventoryCellsSizeDescriptionFunc>k__BackingField; //Field offset: 0x68

	public long BreachTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool BreachWithoutKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	public InventoryCellsSizeDescription InventoryCellsSizeDescription
	{
		 get { } //Length: 37
	}

	public Func<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 LootSpawnPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, InteractDescription interactDescription, Func<InventoryItemDescription> inventoryItemFunc, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, Vector3 interactPoint, bool breachWithoutKey, long breachTime, Vector3 lootSpawnPoint) { }

	[CompilerGenerated]
	public long get_BreachTime() { }

	[CompilerGenerated]
	public bool get_BreachWithoutKey() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public InventoryCellsSizeDescription get_InventoryCellsSizeDescription() { }

	[CompilerGenerated]
	public Func<InventoryCellsSizeDescription> get_InventoryCellsSizeDescriptionFunc() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public Vector3 get_LootSpawnPoint() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	public InventoryItemDescription GetInventoryItem() { }

}

