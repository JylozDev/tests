namespace Models.Models.WorldModel;

public class WorldModel : IWorldModel
{
	[CompilerGenerated]
	private readonly LocationDescription <Location>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IRegularGrids <Grids>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ContentCacheModel <ContentCache>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PhysicsSceneModel <PhysicsScene>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IBattleDataCollections <BattleDataCollections>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly WorldEntitiesModel <WorldEntitiesModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly PhysicsBodiesModel <PhysicsBodies>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TeleportWorldModel <Teleport>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly EventWorldModel <Event>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SafeZoneWorldModel <SafeZone>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly VehiclesWorldModel <Vehicles>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IWorldWaterZonesModel <WaterZones>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IWorldInterruptModel <WorldInterruptModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly RaycastModel <RaycastModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly SphereCastModel <SphereCastModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly ChangeSubscribeEntityModel <ChangeSubscribeEntityModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly InteractRaycastModel <InteractRaycastModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IBroadPhaseCallback <PhysicsBroadPhaseCallback>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly INarrowPhaseCallback <PhysicsNarrowPhaseCallback>k__BackingField; //Field offset: 0xA0

	public override IBattleDataCollections BattleDataCollections
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ChangeSubscribeEntityModel ChangeSubscribeEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ContentCacheModel ContentCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override EventWorldModel Event
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IRegularGrids Grids
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InteractRaycastModel InteractRaycastModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override LocationDescription Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override PhysicsBodiesModel PhysicsBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IBroadPhaseCallback PhysicsBroadPhaseCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override INarrowPhaseCallback PhysicsNarrowPhaseCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override PhysicsSceneModel PhysicsScene
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override RaycastModel RaycastModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override SafeZoneWorldModel SafeZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override SphereCastModel SphereCastModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override TeleportWorldModel Teleport
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override VehiclesWorldModel Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IWorldWaterZonesModel WaterZones
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override WorldEntitiesModel WorldEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IWorldInterruptModel WorldInterruptModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WorldModel(PhysicsSceneModel physicsScene, LocationDescription location, IRegularGrids grids, WorldTickData worldTickData, IParties parties, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, PartiesVehiclesModel partiesVehiclesModel, LocationBoundsModel locationBoundsModel, BattlePartiesUnreleasedSlotsModel partiesUnreleasedSlotsModel, ContentCacheModel contentCache) { }

	[CompilerGenerated]
	public override IBattleDataCollections get_BattleDataCollections() { }

	[CompilerGenerated]
	public override ChangeSubscribeEntityModel get_ChangeSubscribeEntityModel() { }

	[CompilerGenerated]
	public override ContentCacheModel get_ContentCache() { }

	[CompilerGenerated]
	public override EventWorldModel get_Event() { }

	[CompilerGenerated]
	public override IRegularGrids get_Grids() { }

	[CompilerGenerated]
	public override InteractRaycastModel get_InteractRaycastModel() { }

	[CompilerGenerated]
	public override LocationDescription get_Location() { }

	[CompilerGenerated]
	public override PhysicsBodiesModel get_PhysicsBodies() { }

	[CompilerGenerated]
	public override IBroadPhaseCallback get_PhysicsBroadPhaseCallback() { }

	[CompilerGenerated]
	public override INarrowPhaseCallback get_PhysicsNarrowPhaseCallback() { }

	[CompilerGenerated]
	public override PhysicsSceneModel get_PhysicsScene() { }

	[CompilerGenerated]
	public override RaycastModel get_RaycastModel() { }

	[CompilerGenerated]
	public override SafeZoneWorldModel get_SafeZone() { }

	[CompilerGenerated]
	public override SphereCastModel get_SphereCastModel() { }

	[CompilerGenerated]
	public override TeleportWorldModel get_Teleport() { }

	[CompilerGenerated]
	public override VehiclesWorldModel get_Vehicles() { }

	[CompilerGenerated]
	public override IWorldWaterZonesModel get_WaterZones() { }

	[CompilerGenerated]
	public override WorldEntitiesModel get_WorldEntitiesModel() { }

	[CompilerGenerated]
	public override IWorldInterruptModel get_WorldInterruptModel() { }

}

