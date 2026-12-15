namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <WorkbenchTypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <CargoInventorySlotsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <TickPeriod>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <CanCollectChargedCargoReward>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <CollectChargedCargoRewardTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Vector3 <SpawnLootPoint>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> <AvailableSpeedupUpgradeSlotsLazy>k__BackingField; //Field offset: 0x88

	public IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots
	{
		 get { } //Length: 71
	}

	public Lazy<IReadOnlyList`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CanCollectChargedCargoReward
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CargoInventorySlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long CollectChargedCargoRewardTime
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

	public InventoryItemDescription InventoryItemDescription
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
		 get { } //Length: 8
	}

	public Vector3 SpawnLootPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public long TickPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchTypeDescription WorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchDescription(string id, int index, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc, Func<InventoryItemDescription> inventoryItemFunc, int cargoInventorySlotsCount, long tickPeriod, bool canCollectChargedCargoReward, long collectChargedCargoRewardTime, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Lazy<IReadOnlyList`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy) { }

	public IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> get_AvailableSpeedupUpgradeSlots() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> get_AvailableSpeedupUpgradeSlotsLazy() { }

	[CompilerGenerated]
	public bool get_CanCollectChargedCargoReward() { }

	[CompilerGenerated]
	public int get_CargoInventorySlotsCount() { }

	[CompilerGenerated]
	public long get_CollectChargedCargoRewardTime() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	public InventoryItemDescription get_InventoryItemDescription() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_SpawnLootPoint() { }

	[CompilerGenerated]
	public long get_TickPeriod() { }

	public CargoChargeWorkbenchTypeDescription get_WorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_WorkbenchTypeFunc() { }

}

