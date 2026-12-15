namespace Models.References.Builder;

[BinarySerializable]
public class CompoundWallDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BoxColliderDescription[] <BlockingColliders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PlotDefenseBlockDescription <DefenseBlock>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyList<DamageZoneDescription> <DamageZones>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<CompoundWallDoorSlotDescription, PlotDoorDescription>> <DoorsCollection>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> <KinematicObjectsControllersCollection>k__BackingField; //Field offset: 0x58

	public BoxColliderDescription[] BlockingColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<DamageZoneDescription> DamageZones
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotDefenseBlockDescription DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingDefenseSettingsDescription DefenseSettings
	{
		 get { } //Length: 29
	}

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> Doors
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<CompoundWallDoorSlotDescription, PlotDoorDescription>> DoorsCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CompoundWallDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Lazy<IReadOnlyDictionary`2<CompoundWallDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyList<DamageZoneDescription> damageZones) { }

	[CompilerGenerated]
	public BoxColliderDescription[] get_BlockingColliders() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public IReadOnlyList<DamageZoneDescription> get_DamageZones() { }

	[CompilerGenerated]
	public PlotDefenseBlockDescription get_DefenseBlock() { }

	public PlotBuildingDefenseSettingsDescription get_DefenseSettings() { }

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> get_Doors() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<CompoundWallDoorSlotDescription, PlotDoorDescription>> get_DoorsCollection() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public IReadOnlyList<KinematicObjectsControllerDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>> get_KinematicObjectsControllersCollection() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	public InventoryItemDescription GetInventoryItem() { }

}

