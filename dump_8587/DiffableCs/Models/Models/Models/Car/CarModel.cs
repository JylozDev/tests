namespace Models.Models.Car;

public class CarModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly CarInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CarDestroyModel <Destroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly VehicleOwnerModel <CharacterOwner>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PartyVehicleOwnerModel <PartyOwner>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ClanBattleVehicleTeamOwnerModel <ClanBattleVehicleTeamOwnerModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<PlayerRoleDescription> <OwnerRole>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CarControlOwnerModel <ControlOwner>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly CarDriveInputModel <DriveInput>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly CarSteeringInputModel <SteeringInput>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CarHandBrakeInputModel <HandBrakeInput>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CarBurnoutInputModel <BurnoutInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly CarDescription <Description>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly VehicleSuspensionSettingsModel <SuspensionSettings>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly CarTireFrictionSettingsModel <TireFrictionSettings>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly CarSteeringSettingsModel <SteeringSettings>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly CarTransmissionSettingsModel <TransmissionSettings>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CarPhysicsDragSettingsModel <PhysicsDragSettings>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly CarBurnoutSettingsModel <BurnoutSettings>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly VehicleEngineSettingsModel <EngineSettings>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CarUpgradesSettingsModel <UpgradesSettings>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly VehicleTransformModel <Transform>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly VelocityModel <LinearVelocity>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly VelocityModel <AngularVelocity>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly ICarWheelsModel <Wheels>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly VehicleSeatsModel <Seats>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly CarSteeringModel <Steering>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly CarTransmissionModel <Transmission>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly VehicleEngineModel <Engine>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly VehicleEngineRulesModel <EngineRules>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly VehicleSleepModel <Sleep>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly PhysicsAwakeObserverModel <PhysicsAwakeObserver>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly CarParkingModel <Parking>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IEventModel <ParkingEvent>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HandBrake>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <Burnout>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IHitBoxAccessModel <HitBoxAccess>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly HitBoxIdModel <HitBoxId>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly EventsModel <Events>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly ITimelineDataModel<CarTimelineTickData> <TimelineTickData>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly TimelineSnapshotsData<CarTimelineTickData> <TickSnapshots>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly TimelineExtrapolationsData<CarTimelineTickData> <TickExtrapolations>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly ITimelineDataModel<CarTimelineSubTickData> <TimelineSubTickData>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly TimelineSnapshotsData<CarTimelineSubTickData> <SubTickSnapshots>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly TimelineExtrapolationsData<CarTimelineSubTickData> <SubTickExtrapolations>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly PhysicsEntitySubStepSnapshotsModel <SubStepSnapshots>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IEventModel <WarpedEvent>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveModel<CarMoveInputDescription> <MoveInput>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Orientation", "LinearVelocity", "AngularVelocity"})]
	private readonly RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> <TeleportRequest>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly VehicleTrunkPositionModel <TrunkPosition>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <TrunkOpenedModel>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly InteractPositionModel <HoodPosition>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly InteractPositionModel <UndercarriagePosition>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly VehicleExitModel <Exit>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsWarped>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly CarSirenModel <SirenModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsStuckInSurface>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsHornEnabled>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsAvailableToFlip>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly VehicleWaterModel <Water>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsUnowned>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly CarTickDataModel <TickData>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly RadioStationModel <RadioStation>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly VehicleDirtLevelModel <DirtLevel>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly BreachStateEntityModel <TrunkBreachModel>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsHoodOpened>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly CarUpgradesSlotsModel <UpgradesSlots>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsRented>k__BackingField; //Field offset: 0x240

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

	public IPrimitiveModel<Boolean> Burnout
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarBurnoutInputModel BurnoutInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarBurnoutSettingsModel BurnoutSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleOwnerModel CharacterOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarControlOwnerModel ControlOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleDirtLevelModel DirtLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarDriveInputModel DriveInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		 get { } //Length: 8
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

	public IPrimitiveModel<Boolean> HandBrake
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarHandBrakeInputModel HandBrakeInput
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

	public InteractPositionModel HoodPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public CarInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsAvailableToFlip
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsHoodOpened
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsHornEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsStuckInSurface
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

	public VelocityModel LinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<CarMoveInputDescription> MoveInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarParkingModel Parking
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel ParkingEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyVehicleOwnerModel PartyOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsAwakeObserverModel PhysicsAwakeObserver
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarPhysicsDragSettingsModel PhysicsDragSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RadioStationModel RadioStation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSeatsModel Seats
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarSirenModel SirenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSleepModel Sleep
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarSteeringModel Steering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarSteeringInputModel SteeringInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarSteeringSettingsModel SteeringSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineExtrapolationsData<CarTimelineSubTickData> SubTickExtrapolations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineSnapshotsData<CarTimelineSubTickData> SubTickSnapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleSuspensionSettingsModel SuspensionSettings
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

	public CarTickDataModel TickData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineExtrapolationsData<CarTimelineTickData> TickExtrapolations
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimelineSnapshotsData<CarTimelineTickData> TickSnapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITimelineDataModel<CarTimelineSubTickData> TimelineSubTickData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITimelineDataModel<CarTimelineTickData> TimelineTickData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarTireFrictionSettingsModel TireFrictionSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleTransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarTransmissionModel Transmission
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarTransmissionSettingsModel TransmissionSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public InteractPositionModel UndercarriagePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarUpgradesSettingsModel UpgradesSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarUpgradesSlotsModel UpgradesSlots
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

	public ICarWheelsModel Wheels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarModel(int id, CarData data, CarSettingsOverrideModel settingsOverride, bool buildTimelineModels) { }

	[CompilerGenerated]
	public VelocityModel get_AngularVelocity() { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_Burnout() { }

	[CompilerGenerated]
	public CarBurnoutInputModel get_BurnoutInput() { }

	[CompilerGenerated]
	public CarBurnoutSettingsModel get_BurnoutSettings() { }

	[CompilerGenerated]
	public VehicleOwnerModel get_CharacterOwner() { }

	[CompilerGenerated]
	public ClanBattleVehicleTeamOwnerModel get_ClanBattleVehicleTeamOwnerModel() { }

	[CompilerGenerated]
	public CarControlOwnerModel get_ControlOwner() { }

	[CompilerGenerated]
	public CarDescription get_Description() { }

	[CompilerGenerated]
	public CarDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public VehicleDirtLevelModel get_DirtLevel() { }

	[CompilerGenerated]
	public CarDriveInputModel get_DriveInput() { }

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
	public IPrimitiveModel<Boolean> get_HandBrake() { }

	[CompilerGenerated]
	public CarHandBrakeInputModel get_HandBrakeInput() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public IHitBoxAccessModel get_HitBoxAccess() { }

	[CompilerGenerated]
	public HitBoxIdModel get_HitBoxId() { }

	[CompilerGenerated]
	public InteractPositionModel get_HoodPosition() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public CarInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsAvailableToFlip() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsHoodOpened() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsHornEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsRented() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsStuckInSurface() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsUnowned() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsWarped() { }

	[CompilerGenerated]
	public VelocityModel get_LinearVelocity() { }

	[CompilerGenerated]
	public IPrimitiveModel<CarMoveInputDescription> get_MoveInput() { }

	[CompilerGenerated]
	public IPrimitiveModel<PlayerRoleDescription> get_OwnerRole() { }

	[CompilerGenerated]
	public CarParkingModel get_Parking() { }

	[CompilerGenerated]
	public IEventModel get_ParkingEvent() { }

	[CompilerGenerated]
	public PartyVehicleOwnerModel get_PartyOwner() { }

	[CompilerGenerated]
	public PhysicsAwakeObserverModel get_PhysicsAwakeObserver() { }

	[CompilerGenerated]
	public CarPhysicsDragSettingsModel get_PhysicsDragSettings() { }

	[CompilerGenerated]
	public RadioStationModel get_RadioStation() { }

	[CompilerGenerated]
	public VehicleSeatsModel get_Seats() { }

	[CompilerGenerated]
	public CarSirenModel get_SirenModel() { }

	[CompilerGenerated]
	public VehicleSleepModel get_Sleep() { }

	[CompilerGenerated]
	public CarSteeringModel get_Steering() { }

	[CompilerGenerated]
	public CarSteeringInputModel get_SteeringInput() { }

	[CompilerGenerated]
	public CarSteeringSettingsModel get_SteeringSettings() { }

	[CompilerGenerated]
	public PhysicsEntitySubStepSnapshotsModel get_SubStepSnapshots() { }

	[CompilerGenerated]
	public TimelineExtrapolationsData<CarTimelineSubTickData> get_SubTickExtrapolations() { }

	[CompilerGenerated]
	public TimelineSnapshotsData<CarTimelineSubTickData> get_SubTickSnapshots() { }

	[CompilerGenerated]
	public VehicleSuspensionSettingsModel get_SuspensionSettings() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`4<Vector3, Quaternion, Vector3, Vector3>> get_TeleportRequest() { }

	[CompilerGenerated]
	public CarTickDataModel get_TickData() { }

	[CompilerGenerated]
	public TimelineExtrapolationsData<CarTimelineTickData> get_TickExtrapolations() { }

	[CompilerGenerated]
	public TimelineSnapshotsData<CarTimelineTickData> get_TickSnapshots() { }

	[CompilerGenerated]
	public ITimelineDataModel<CarTimelineSubTickData> get_TimelineSubTickData() { }

	[CompilerGenerated]
	public ITimelineDataModel<CarTimelineTickData> get_TimelineTickData() { }

	[CompilerGenerated]
	public CarTireFrictionSettingsModel get_TireFrictionSettings() { }

	[CompilerGenerated]
	public VehicleTransformModel get_Transform() { }

	[CompilerGenerated]
	public CarTransmissionModel get_Transmission() { }

	[CompilerGenerated]
	public CarTransmissionSettingsModel get_TransmissionSettings() { }

	[CompilerGenerated]
	public BreachStateEntityModel get_TrunkBreachModel() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_TrunkOpenedModel() { }

	[CompilerGenerated]
	public VehicleTrunkPositionModel get_TrunkPosition() { }

	[CompilerGenerated]
	public InteractPositionModel get_UndercarriagePosition() { }

	[CompilerGenerated]
	public CarUpgradesSettingsModel get_UpgradesSettings() { }

	[CompilerGenerated]
	public CarUpgradesSlotsModel get_UpgradesSlots() { }

	[CompilerGenerated]
	public IEventModel get_WarpedEvent() { }

	[CompilerGenerated]
	public VehicleWaterModel get_Water() { }

	[CompilerGenerated]
	public ICarWheelsModel get_Wheels() { }

	[CompilerGenerated]
	public void set_BodyId(PhysicsBodyId value) { }

}

