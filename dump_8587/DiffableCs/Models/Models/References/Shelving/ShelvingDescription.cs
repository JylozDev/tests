namespace Models.References.Shelving;

[BinarySerializable]
public class ShelvingDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoInventoryDescription <CargoInventoryDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsProtected>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly long <BreachTime>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Vector3 <LootSpawnPoint>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x70

	public long BreachTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription CargoInventoryDescription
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

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsProtected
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

	public ShelvingDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, CargoInventoryDescription cargoInventoryDescription, Vector3 interactPoint, InteractDescription interactDescription, bool isProtected, long breachTime, Vector3 lootSpawnPoint) { }

	[CompilerGenerated]
	public long get_BreachTime() { }

	[CompilerGenerated]
	public CargoInventoryDescription get_CargoInventoryDescription() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public bool get_IsProtected() { }

	[CompilerGenerated]
	public Vector3 get_LootSpawnPoint() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	public InventoryItemDescription GetInventoryItem() { }

}

