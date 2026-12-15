namespace Models.Models.WorldModel;

public interface IWorldModel
{

	public IBattleDataCollections BattleDataCollections
	{
		 get { } //Length: 0
	}

	public ChangeSubscribeEntityModel ChangeSubscribeEntityModel
	{
		 get { } //Length: 0
	}

	public ContentCacheModel ContentCache
	{
		 get { } //Length: 0
	}

	public EventWorldModel Event
	{
		 get { } //Length: 0
	}

	public IRegularGrids Grids
	{
		 get { } //Length: 0
	}

	public InteractRaycastModel InteractRaycastModel
	{
		 get { } //Length: 0
	}

	public LocationDescription Location
	{
		 get { } //Length: 0
	}

	public PhysicsBodiesModel PhysicsBodies
	{
		 get { } //Length: 0
	}

	public IBroadPhaseCallback PhysicsBroadPhaseCallback
	{
		 get { } //Length: 0
	}

	public INarrowPhaseCallback PhysicsNarrowPhaseCallback
	{
		 get { } //Length: 0
	}

	public PhysicsSceneModel PhysicsScene
	{
		 get { } //Length: 0
	}

	public RaycastModel RaycastModel
	{
		 get { } //Length: 0
	}

	public SafeZoneWorldModel SafeZone
	{
		 get { } //Length: 0
	}

	public SphereCastModel SphereCastModel
	{
		 get { } //Length: 0
	}

	public TeleportWorldModel Teleport
	{
		 get { } //Length: 0
	}

	public VehiclesWorldModel Vehicles
	{
		 get { } //Length: 0
	}

	public IWorldWaterZonesModel WaterZones
	{
		 get { } //Length: 0
	}

	public WorldEntitiesModel WorldEntitiesModel
	{
		 get { } //Length: 0
	}

	public IWorldInterruptModel WorldInterruptModel
	{
		 get { } //Length: 0
	}

	public IBattleDataCollections get_BattleDataCollections() { }

	public ChangeSubscribeEntityModel get_ChangeSubscribeEntityModel() { }

	public ContentCacheModel get_ContentCache() { }

	public EventWorldModel get_Event() { }

	public IRegularGrids get_Grids() { }

	public InteractRaycastModel get_InteractRaycastModel() { }

	public LocationDescription get_Location() { }

	public PhysicsBodiesModel get_PhysicsBodies() { }

	public IBroadPhaseCallback get_PhysicsBroadPhaseCallback() { }

	public INarrowPhaseCallback get_PhysicsNarrowPhaseCallback() { }

	public PhysicsSceneModel get_PhysicsScene() { }

	public RaycastModel get_RaycastModel() { }

	public SafeZoneWorldModel get_SafeZone() { }

	public SphereCastModel get_SphereCastModel() { }

	public TeleportWorldModel get_Teleport() { }

	public VehiclesWorldModel get_Vehicles() { }

	public IWorldWaterZonesModel get_WaterZones() { }

	public WorldEntitiesModel get_WorldEntitiesModel() { }

	public IWorldInterruptModel get_WorldInterruptModel() { }

}

