namespace Models.References.Plot;

public class PlotSchemeDescription : Identified
{
	[CompilerGenerated]
	private static readonly PlotSchemeDescription <SettlementPlotScheme3>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Obbs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <WallObbs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BoxColliderDescription <BlockingCollider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly OrientedPoint <Enter>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <CharacterPlotTeleportOutPoints>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehiclePlotTeleportOutPoints>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <CharacterBuilderTeleportOutPoints>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehicleBuilderTeleportOutPoints>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <VehicleSlotsVehicleTeleportOutPoints>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Vector3 <RentSignPosition>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Vector3 <RentMarkerPosition>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	private readonly Vector3 <BuilderConstructionSlotsPosition>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly PlotConstructionSlotDescription <MainBuildingSlot>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly PlotConstructionSlotDescription <CompoundWallSlot>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> <OutbuildingSlots>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Vector3 <MainBuildingLootPosition>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly Vector3 <CompoundWallLootPosition>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> <OutbuildingLootPositions>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IReadOnlyList<Vector3> <MainBuildingLootTeleportOutPoints>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> <OutbuildingLootTeleportOutPoints>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly CollidersDescription <ArchitectTableColliders>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <ArchitectTableObbs>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly InteractDescription <ArchitectTableInteractDescription>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly Vector3 <EmptySpotPlotLootPosition>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly Vector3 <OccupiedSpotPlotLootPosition>k__BackingField; //Field offset: 0x134
	[CompilerGenerated]
	private readonly float <DiagonalSizeXZ>k__BackingField; //Field offset: 0x140

	public CollidersDescription ArchitectTableColliders
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InteractDescription ArchitectTableInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> ArchitectTableObbs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BoxColliderDescription BlockingCollider
	{
		[CompilerGenerated]
		 get { } //Length: 43
	}

	public Vector3 BuilderConstructionSlotsPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public IReadOnlyList<OrientedPoint> CharacterBuilderTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OrientedPoint> CharacterPlotTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 CompoundWallLootPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public PlotConstructionSlotDescription CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float DiagonalSizeXZ
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public Vector3 EmptySpotPlotLootPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public OrientedPoint Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 MainBuildingLootPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public IReadOnlyList<Vector3> MainBuildingLootTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotConstructionSlotDescription MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> Obbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 OccupiedSpotPlotLootPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> OutbuildingLootPositions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> OutbuildingLootTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 RentMarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 RentSignPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public static PlotSchemeDescription SettlementPlotScheme3
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public IReadOnlyList<OrientedPoint> VehicleBuilderTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OrientedPoint> VehiclePlotTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OrientedPoint> VehicleSlotsVehicleTeleportOutPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<OBB> WallObbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static PlotSchemeDescription() { }

	private PlotSchemeDescription(string id, IReadOnlyList<OBB> obbs, IReadOnlyList<OBB> wallObbs, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, PlotConstructionSlotDescription mainBuildingSlot, PlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> outbuildingSlots, Vector3 rentSignPosition, Vector3 rentMarkerPosition, Vector3 builderConstructionSlotsPosition, Vector3 mainBuildingLootPosition, Vector3 compoundWallLootPosition, IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> outbuildingLootPositions, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> outbuildingLootTeleportOutPoints, CollidersDescription architectTableColliders, IReadOnlyList<OBB> architectTableObbs, InteractDescription architectTableInteractDescription, CollidersDescription colliders, Vector3 emptySpotPlotLootPosition, Vector3 occupiedSpotPlotLootPosition) { }

	[CompilerGenerated]
	public CollidersDescription get_ArchitectTableColliders() { }

	[CompilerGenerated]
	public InteractDescription get_ArchitectTableInteractDescription() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_ArchitectTableObbs() { }

	[CompilerGenerated]
	public BoxColliderDescription get_BlockingCollider() { }

	[CompilerGenerated]
	public Vector3 get_BuilderConstructionSlotsPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_CharacterBuilderTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_CharacterPlotTeleportOutPoints() { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public Vector3 get_CompoundWallLootPosition() { }

	[CompilerGenerated]
	public PlotConstructionSlotDescription get_CompoundWallSlot() { }

	[CompilerGenerated]
	public float get_DiagonalSizeXZ() { }

	[CompilerGenerated]
	public Vector3 get_EmptySpotPlotLootPosition() { }

	[CompilerGenerated]
	public OrientedPoint get_Enter() { }

	[CompilerGenerated]
	public Vector3 get_MainBuildingLootPosition() { }

	[CompilerGenerated]
	public IReadOnlyList<Vector3> get_MainBuildingLootTeleportOutPoints() { }

	[CompilerGenerated]
	public PlotConstructionSlotDescription get_MainBuildingSlot() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Obbs() { }

	[CompilerGenerated]
	public Vector3 get_OccupiedSpotPlotLootPosition() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> get_OutbuildingLootPositions() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList`1<Vector3>> get_OutbuildingLootTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> get_OutbuildingSlots() { }

	[CompilerGenerated]
	public Vector3 get_RentMarkerPosition() { }

	[CompilerGenerated]
	public Vector3 get_RentSignPosition() { }

	[CompilerGenerated]
	public static PlotSchemeDescription get_SettlementPlotScheme3() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehicleBuilderTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehiclePlotTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_VehicleSlotsVehicleTeleportOutPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_WallObbs() { }

}

