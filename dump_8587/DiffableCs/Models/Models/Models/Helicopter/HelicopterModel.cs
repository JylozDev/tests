namespace Models.Models.Helicopter;

public class HelicopterModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly HelicopterInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HelicopterDestroyModel <Destroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HelicopterThrustInputModel <ThrustInput>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HelicopterTiltInputModel <TiltInput>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HelicopterRotationInputModel <RotationInput>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HelicopterDescription <Description>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HelicopterHandlingSettingsModel <HandlingSettings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly VehicleSuspensionSettingsModel <SuspensionSettings>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly HelicopterChassisSettingsModel <ChassisSettings>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly VehicleEngineSettingsModel <EngineSettings>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly VehicleTransformModel <Transform>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly VelocityModel <LinearVelocity>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly VelocityModel <AngularVelocity>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly HelicopterWheelsModel <Wheels>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly VehicleSeatsModel <Seats>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly VehicleEngineModel <Engine>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly VehicleEngineRulesModel <EngineRules>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly VehicleSleepModel <Sleep>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly PhysicsAwakeObserverModel <PhysicsAwakeObserver>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IHitBoxAccessModel <HitBoxAccess>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly HitBoxIdModel <HitBoxId>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
	private readonly RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> <TeleportRequest>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly HelicopterControlOwnerModel <ControlOwner>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly VehicleOwnerModel <CharacterOwner>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly PartyVehicleOwnerModel <PartyOwner>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveModel<PlayerRoleDescription> <OwnerRole>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly VehicleExitModel <Exit>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ITimelineDataModel<HelicopterTimelineData> <TimelineData>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly TimelineSnapshotsData<HelicopterTimelineData> <Snapshots>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly TimelineExtrapolationsData<HelicopterTimelineData> <Extrapolation>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly PhysicsEntitySubStepSnapshotsModel <SubStepSnapshots>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly EventsModel <Events>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IEventModel <WarpedEvent>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsWarped>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsUnowned>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly VehicleWaterModel <Water>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly VehicleTrunkPositionModel <TrunkPosition>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <TrunkOpenedModel>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly HelicopterTickDataModel <TickData>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly RadioStationModel <RadioStation>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly ClanBattleVehicleTeamOwnerModel <ClanBattleVehicleTeamOwnerModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly VehicleDirtLevelModel <DirtLevel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly BreachStateEntityModel <TrunkBreachModel>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private IPrimitiveModel<Boolean> <IsRented>k__BackingField; //Field offset: 0x188

	public VelocityModel AngularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsBodyId BodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public VehicleOwnerModel CharacterOwner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterChassisSettingsModel ChassisSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterControlOwnerModel ControlOwner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleDirtLevelModel DirtLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleEngineModel Engine
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleEngineRulesModel EngineRules
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleEngineSettingsModel EngineSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EventsModel Events
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleExitModel Exit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineExtrapolationsData<HelicopterTimelineData> Extrapolation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterHandlingSettingsModel HandlingSettings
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

	public IHitBoxAccessModel HitBoxAccess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HitBoxIdModel HitBoxId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public HelicopterInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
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

	public VelocityModel LinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyVehicleOwnerModel PartyOwner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RadioStationModel RadioStation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterRotationInputModel RotationInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatsModel Seats
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSleepModel Sleep
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineSnapshotsData<HelicopterTimelineData> Snapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSuspensionSettingsModel SuspensionSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
	public RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> TeleportRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterThrustInputModel ThrustInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterTickDataModel TickData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterTiltInputModel TiltInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimelineDataModel<HelicopterTimelineData> TimelineData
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

	public HelicopterWheelsModel Wheels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterModel(int id, HelicopterData data, HelicopterSettingsOverrideModel settingsOverride, bool buildTimelineModels) { }

	[CompilerGenerated]
	public VelocityModel get_AngularVelocity() { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public VehicleOwnerModel get_CharacterOwner() { }

	[CompilerGenerated]
	public HelicopterChassisSettingsModel get_ChassisSettings() { }

	[CompilerGenerated]
	public ClanBattleVehicleTeamOwnerModel get_ClanBattleVehicleTeamOwnerModel() { }

	[CompilerGenerated]
	public HelicopterControlOwnerModel get_ControlOwner() { }

	[CompilerGenerated]
	public HelicopterDescription get_Description() { }

	[CompilerGenerated]
	public HelicopterDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public VehicleDirtLevelModel get_DirtLevel() { }

	[CompilerGenerated]
	public VehicleEngineModel get_Engine() { }

	[CompilerGenerated]
	public VehicleEngineRulesModel get_EngineRules() { }

	[CompilerGenerated]
	public VehicleEngineSettingsModel get_EngineSettings() { }

	[CompilerGenerated]
	public EventsModel get_Events() { }

	[CompilerGenerated]
	public VehicleExitModel get_Exit() { }

	[CompilerGenerated]
	public TimelineExtrapolationsData<HelicopterTimelineData> get_Extrapolation() { }

	[CompilerGenerated]
	public HelicopterHandlingSettingsModel get_HandlingSettings() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public IHitBoxAccessModel get_HitBoxAccess() { }

	[CompilerGenerated]
	public HitBoxIdModel get_HitBoxId() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public HelicopterInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsRented() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsUnowned() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsWarped() { }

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
	public HelicopterRotationInputModel get_RotationInput() { }

	[CompilerGenerated]
	public VehicleSeatsModel get_Seats() { }

	[CompilerGenerated]
	public VehicleSleepModel get_Sleep() { }

	[CompilerGenerated]
	public TimelineSnapshotsData<HelicopterTimelineData> get_Snapshots() { }

	[CompilerGenerated]
	public PhysicsEntitySubStepSnapshotsModel get_SubStepSnapshots() { }

	[CompilerGenerated]
	public VehicleSuspensionSettingsModel get_SuspensionSettings() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> get_TeleportRequest() { }

	[CompilerGenerated]
	public HelicopterThrustInputModel get_ThrustInput() { }

	[CompilerGenerated]
	public HelicopterTickDataModel get_TickData() { }

	[CompilerGenerated]
	public HelicopterTiltInputModel get_TiltInput() { }

	[CompilerGenerated]
	public ITimelineDataModel<HelicopterTimelineData> get_TimelineData() { }

	[CompilerGenerated]
	public VehicleTransformModel get_Transform() { }

	[CompilerGenerated]
	public BreachStateEntityModel get_TrunkBreachModel() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_TrunkOpenedModel() { }

	[CompilerGenerated]
	public VehicleTrunkPositionModel get_TrunkPosition() { }

	[CompilerGenerated]
	public IEventModel get_WarpedEvent() { }

	[CompilerGenerated]
	public VehicleWaterModel get_Water() { }

	[CompilerGenerated]
	public HelicopterWheelsModel get_Wheels() { }

	[CompilerGenerated]
	public void set_BodyId(PhysicsBodyId value) { }

	[CompilerGenerated]
	public void set_IsRented(IPrimitiveModel<Boolean> value) { }

}

