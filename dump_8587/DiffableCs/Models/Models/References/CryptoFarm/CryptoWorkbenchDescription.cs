namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly int <VideoCardSlotsCount>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly int <SpeedupSlotsCount>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly int <CoolingSlotsCount>k__BackingField; //Field offset: 0x68

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CoolingSlotsCount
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

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public int SpeedupSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int VideoCardSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CryptoWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, int videoCardSlotsCount, int speedupSlotsCount, int coolingSlotsCount) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public int get_CoolingSlotsCount() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

	[CompilerGenerated]
	public int get_SpeedupSlotsCount() { }

	[CompilerGenerated]
	public int get_VideoCardSlotsCount() { }

}

