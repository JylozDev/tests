namespace Models.References.Plot;

public class PlotDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly AABB <Aabb>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly OrientedPoint <Enter>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <CharacterPlotTeleportOutPoints>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehiclePlotTeleportOutPoints>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyList<Vector3> <LootPlotTeleportOutPoints>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <CharacterBuilderTeleportOutPoints>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehicleBuilderTeleportOutPoints>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehicleSlotsVehicleTeleportOutPoints>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Vector3 <RentSignPosition>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Vector3 <BuilderConstructionSlotsPosition>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly LocationPlotConstructionSlotDescription <MainBuildingSlot>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly MainBuildingEntityIds <MainBuildingEntityIds>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly LocationPlotConstructionSlotDescription <CompoundWallSlot>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CompoundWallEntityIds <CompoundWallEntityIds>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> <OutbuildingSlots>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> <OutbuildingEntityIds>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly LocationBuildingLootDescription <MainBuildingLoot>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> <OutbuildingLoots>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly LocationBuildingLootDescription <CompoundWallLoot>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IReadOnlyList<Vector3> <MainBuildingLootTeleportOutPoints>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> <OutbuildingLootTeleportOutPoints>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ArchitectTableDescription <ArchitectTableDescription>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly HashSet<Int32> <MainBuildingEntities>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Int32, OutbuildingSlotDescription> <OutbuildingsEntities>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly HashSet<Int32> <CompoundWallEntities>k__BackingField; //Field offset: 0x110

	public AABB Aabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public ArchitectTableDescription ArchitectTableDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 BuilderConstructionSlotsPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public IReadOnlyList<OrientedPoint> CharacterBuilderTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OrientedPoint> CharacterPlotTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> CompoundWallEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompoundWallEntityIds CompoundWallEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationBuildingLootDescription CompoundWallLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPlotConstructionSlotDescription CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OrientedPoint Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Vector3> LootPlotTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> MainBuildingEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MainBuildingEntityIds MainBuildingEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationBuildingLootDescription MainBuildingLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Vector3> MainBuildingLootTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPlotConstructionSlotDescription MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> OutbuildingEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> OutbuildingLoots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> OutbuildingLootTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<Int32, OutbuildingSlotDescription> OutbuildingsEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 RentSignPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public IReadOnlyList<OrientedPoint> VehicleBuilderTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OrientedPoint> VehiclePlotTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OrientedPoint> VehicleSlotsVehicleTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotDescription(Vector3 position, Quaternion orientation, IReadOnlyList<OBB> obbs, AABB aabb, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<Vector3> lootPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, Vector3 rentSignPosition, Vector3 builderConstructionSlotsPosition, LocationPlotConstructionSlotDescription mainBuildingSlot, LocationPlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> outbuildingSlots, MainBuildingEntityIds mainBuildingEntityIds, Dictionary<OutbuildingSlotDescription, OutbuildingEntityIds> outbuildingEntityIds, CompoundWallEntityIds compoundWallEntityIds, LocationBuildingLootDescription mainBuildingLoot, Dictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> outbuildingLoots, LocationBuildingLootDescription compoundWallLoot, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> outbuildingLootTeleportOutPoints, ArchitectTableDescription architectTableDescription, HashSet<Int32> mainBuildingEntities, IReadOnlyDictionary<Int32, OutbuildingSlotDescription> outbuildingsEntities, HashSet<Int32> compoundWallEntities) { }

	[CompilerGenerated]
	public AABB get_Aabb() { }

	[CompilerGenerated]
	public ArchitectTableDescription get_ArchitectTableDescription() { }

	[CompilerGenerated]
	public Vector3 get_BuilderConstructionSlotsPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_CharacterBuilderTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_CharacterPlotTeleportOutPoints() { }

	[CompilerGenerated]
	public HashSet<Int32> get_CompoundWallEntities() { }

	[CompilerGenerated]
	public CompoundWallEntityIds get_CompoundWallEntityIds() { }

	[CompilerGenerated]
	public LocationBuildingLootDescription get_CompoundWallLoot() { }

	[CompilerGenerated]
	public LocationPlotConstructionSlotDescription get_CompoundWallSlot() { }

	[CompilerGenerated]
	public OrientedPoint get_Enter() { }

	[CompilerGenerated]
	public IReadOnlyList<Vector3> get_LootPlotTeleportOutPoints() { }

	[CompilerGenerated]
	public HashSet<Int32> get_MainBuildingEntities() { }

	[CompilerGenerated]
	public MainBuildingEntityIds get_MainBuildingEntityIds() { }

	[CompilerGenerated]
	public LocationBuildingLootDescription get_MainBuildingLoot() { }

	[CompilerGenerated]
	public IReadOnlyList<Vector3> get_MainBuildingLootTeleportOutPoints() { }

	[CompilerGenerated]
	public LocationPlotConstructionSlotDescription get_MainBuildingSlot() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> get_OutbuildingEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> get_OutbuildingLoots() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> get_OutbuildingLootTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Int32, OutbuildingSlotDescription> get_OutbuildingsEntities() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> get_OutbuildingSlots() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_RentSignPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehicleBuilderTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehiclePlotTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehicleSlotsVehicleTeleportOutPoints() { }

}

