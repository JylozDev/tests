namespace Models.Models.Vehicle;

public class VehicleModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <HasTrunk>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly VehicleGroupType <GroupType>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	private readonly VehicleInteractDescription <Interact>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VehicleTransformModel <Transform>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly VehicleSeatsModel <Seats>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly VehicleEngineModel <Engine>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly VehicleOwnerModel <CharacterOwner>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PartyVehicleOwnerModel <PartyOwner>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<PlayerRoleDescription> <OwnerRole>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly VehicleExitModel <Exit>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly VelocityModel <LinearVelocity>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly VelocityModel <AngularVelocity>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly VehicleSleepModel <Sleep>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly PhysicsAwakeObserverModel <PhysicsAwakeObserver>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly PhysicsEntitySubStepSnapshotsModel <SubStepSnapshots>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsWarped>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsUnowned>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly VehicleWaterModel <Water>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CompoundShape <ColliderShapeRelativeToCenterOfMass>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxLocalPositionRelativeToCenterOfMass>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxSize>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly Vector3 <InertiaBoxShapeSize>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
	private readonly RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> <TeleportRequest>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IEventModel <WarpedEvent>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly bool <CanRefillCopAmmo>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly VehicleTrunkPositionModel <TrunkPosition>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly Vector3 <TrunkLocalPosition>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <TrunkOpenedModel>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly VehicleTypeDescription <VehicleType>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsRented>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly int <LeaveSafeZoneFlags>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly RadioStationModel <RadioStation>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly VehicleDirtLevelModel <DirtLevel>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly ClanBattleVehicleTeamOwnerModel <ClanBattleTeamOwner>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly float <VerticalDistanceFromPivotToGroundInRest>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly float <VerticalLocalCenterFromGroundInRestRelativeToPivot>k__BackingField; //Field offset: 0x14C
	[CompilerGenerated]
	private readonly BreachStateEntityModel <TrunkBreachModel>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IHitBoxAccessModel <HitBoxAccess>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly VehicleTickDataModel <TickData>k__BackingField; //Field offset: 0x160

	public VelocityModel AngularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsBodyId BodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 BoundingBoxSize
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public bool CanRefillCopAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleOwnerModel CharacterOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleVehicleTeamOwnerModel ClanBattleTeamOwner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompoundShape ColliderShapeRelativeToCenterOfMass
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleDirtLevelModel DirtLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleEngineModel Engine
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleExitModel Exit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleGroupType GroupType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HasFreeCargoSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IHitBoxAccessModel HitBoxAccess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public Vector3 InertiaBoxShapeSize
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public VehicleInteractDescription Interact
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsUnowned
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsWarped
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int LeaveSafeZoneFlags
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public VelocityModel LinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyVehicleOwnerModel PartyOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RadioStationModel RadioStation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSeatsModel Seats
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSleepModel Sleep
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
	public RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> TeleportRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleTickDataModel TickData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleTransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreachStateEntityModel TrunkBreachModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 TrunkLocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public InteractableObjectOpenedModel TrunkOpenedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleTrunkPositionModel TrunkPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleTypeDescription VehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float VerticalDistanceFromPivotToGroundInRest
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public IEventModel WarpedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleWaterModel Water
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleModel(int id, PhysicsBodyId bodyId, bool hasTrunk, VehicleGroupType groupType, VehicleInteractDescription interact, VehicleTransformModel transform, VehicleSeatsModel seats, VehicleOwnerModel characterOwner, PartyVehicleOwnerModel partyOwner, IPrimitiveModel<PlayerRoleDescription> ownerRole, PhysicsEntitySubStepSnapshotsModel subStepSnapshots, IPrimitiveModel<Boolean> isUnowned, Vector3 boundingBoxLocalPositionRelativeToCenterOfMass, Vector3 boundingBoxSize, RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> teleportRequest, IEventModel warpedEvent, IPrimitiveModel<Boolean> isWarped, CompoundShape colliderShapeRelativeToCenterOfMass, Vector3 inertiaBoxShapeSize, VelocityModel linearVelocity, VelocityModel angularVelocity, VehicleExitModel exit, IPrimitiveModel<Boolean> hasFreeCargoSlot, IPrimitiveModel<Boolean> hasCargo, VehicleTrunkPositionModel trunkPosition, bool canRefillCopAmmo, Vector3 trunkLocalPosition, InteractableObjectOpenedModel trunkOpenedModel, VehicleTypeDescription vehicleType, IPrimitiveModel<Boolean> isRented, int leaveSafeZoneFlags, RadioStationModel radioStation, VehicleDirtLevelModel dirtLevelModel, ClanBattleVehicleTeamOwnerModel clanBattleTeamOwner, VehicleSleepModel sleep, PhysicsAwakeObserverModel physicsAwakeObserver, float verticalDistanceFromPivotToGroundInRest, float verticalLocalCenterFromGroundInRestRelativeToPivot, BreachStateEntityModel trunkBreachModel, VehicleWaterModel water, VehicleEngineModel engine, VehicleTickDataModel tickData, IHitBoxAccessModel hitBoxAccess) { }

	[CompilerGenerated]
	public VelocityModel get_AngularVelocity() { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxLocalPositionRelativeToCenterOfMass() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxSize() { }

	[CompilerGenerated]
	public bool get_CanRefillCopAmmo() { }

	[CompilerGenerated]
	public VehicleOwnerModel get_CharacterOwner() { }

	[CompilerGenerated]
	public ClanBattleVehicleTeamOwnerModel get_ClanBattleTeamOwner() { }

	[CompilerGenerated]
	public CompoundShape get_ColliderShapeRelativeToCenterOfMass() { }

	[CompilerGenerated]
	public VehicleDirtLevelModel get_DirtLevel() { }

	[CompilerGenerated]
	public VehicleEngineModel get_Engine() { }

	[CompilerGenerated]
	public VehicleExitModel get_Exit() { }

	[CompilerGenerated]
	public VehicleGroupType get_GroupType() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public bool get_HasTrunk() { }

	[CompilerGenerated]
	public IHitBoxAccessModel get_HitBoxAccess() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public Vector3 get_InertiaBoxShapeSize() { }

	[CompilerGenerated]
	public VehicleInteractDescription get_Interact() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsRented() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsUnowned() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsWarped() { }

	[CompilerGenerated]
	public int get_LeaveSafeZoneFlags() { }

	[CompilerGenerated]
	public VelocityModel get_LinearVelocity() { }

	[CompilerGenerated]
	public IPrimitiveModel<PlayerRoleDescription> get_OwnerRole() { }

	[CompilerGenerated]
	public PartyVehicleOwnerModel get_PartyOwner() { }

	[CompilerGenerated]
	public PhysicsAwakeObserverModel get_PhysicsAwakeObserver() { }

	[CompilerGenerated]
	public RadioStationModel get_RadioStation() { }

	[CompilerGenerated]
	public VehicleSeatsModel get_Seats() { }

	[CompilerGenerated]
	public VehicleSleepModel get_Sleep() { }

	[CompilerGenerated]
	public PhysicsEntitySubStepSnapshotsModel get_SubStepSnapshots() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> get_TeleportRequest() { }

	[CompilerGenerated]
	public VehicleTickDataModel get_TickData() { }

	[CompilerGenerated]
	public VehicleTransformModel get_Transform() { }

	[CompilerGenerated]
	public BreachStateEntityModel get_TrunkBreachModel() { }

	[CompilerGenerated]
	public Vector3 get_TrunkLocalPosition() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_TrunkOpenedModel() { }

	[CompilerGenerated]
	public VehicleTrunkPositionModel get_TrunkPosition() { }

	[CompilerGenerated]
	public VehicleTypeDescription get_VehicleType() { }

	[CompilerGenerated]
	public float get_VerticalDistanceFromPivotToGroundInRest() { }

	[CompilerGenerated]
	public float get_VerticalLocalCenterFromGroundInRestRelativeToPivot() { }

	[CompilerGenerated]
	public IEventModel get_WarpedEvent() { }

	[CompilerGenerated]
	public VehicleWaterModel get_Water() { }

}

