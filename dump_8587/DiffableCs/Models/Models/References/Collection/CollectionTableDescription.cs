namespace Models.References.Collection;

[BinarySerializable]
public class CollectionTableDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <RewardPosition>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Vector3 <RewardInteractPoint>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly Vector3 <LootSpawnPoint>k__BackingField; //Field offset: 0x68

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

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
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

	public Vector3 RewardInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 RewardPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CollectionTableDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Vector3 interactPoint, InteractDescription interactDescription, Vector3 rewardPosition, Vector3 rewardInteractPoint, Vector3 lootSpawnPoint) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Vector3 get_LootSpawnPoint() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_RewardInteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_RewardPosition() { }

}

