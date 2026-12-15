namespace Models.Data.Car;

public class CarData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<VehicleSeatSlotDescription, VehicleSeatData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal VehicleSeatData <.ctor>b__0_0(VehicleSeatSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly CarDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ParkingOverTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector4> <Orientation>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <LinearVelocity>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <AngularVelocity>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CarWheelData <FlWheel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly CarWheelData <FrWheel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly CarWheelData <BlWheel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CarWheelData <BrWheel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> <Seats>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly CarSteeringData <Steering>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HandBrake>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <Burnout>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<CarMoveInputDescription> <MoveInput>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly CarTransmissionData <Transmission>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsTrunkOpened>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsHoodOpened>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsWarped>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSirenEnabled>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsStuckInSurface>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasFreeCargoSlot>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsHornEnabled>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasCargo>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsAvailableToFlip>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EngineStateChangeOverTs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <EngineActive>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsDrowned>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleWaterStateDescription> <WaterState>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsUnowned>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <OwnerPublicId>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<PlayerRoleDescription> <OwnerRole>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<RadioStationDescription> <RadioStation>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DirtLevel>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanBattleTeamDescription> <ClanBattleTeamOwner>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SleepCounter>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly BreachEntityData <TrunkBreachData>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly CarUpgradesSlotsData <UpgradesSlots>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRented>k__BackingField; //Field offset: 0x150

	public IPrimitiveData<Vector3> AngularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelData BlWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelData BrWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> Burnout
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ClanBattleTeamDescription> ClanBattleTeamOwner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DirtLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> EngineActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> EngineStateChangeOverTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarWheelData FlWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelData FrWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HandBrake
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HasFreeCargoSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsAvailableToFlip
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsDrowned
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsHoodOpened
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsHornEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsSirenEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsStuckInSurface
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsTrunkOpened
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsUnowned
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsWarped
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Vector3> LinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CarMoveInputDescription> MoveInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Vector4> Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> OwnerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PlayerRoleDescription> OwnerRole
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ParkingOverTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Vector3> Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RadioStationDescription> RadioStation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> Seats
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SleepCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarSteeringData Steering
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTransmissionData Transmission
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BreachEntityData TrunkBreachData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarUpgradesSlotsData UpgradesSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<VehicleWaterStateDescription> WaterState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarData(CarDescription description) { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_AngularVelocity() { }

	[CompilerGenerated]
	public CarWheelData get_BlWheel() { }

	[CompilerGenerated]
	public CarWheelData get_BrWheel() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_Burnout() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanBattleTeamDescription> get_ClanBattleTeamOwner() { }

	[CompilerGenerated]
	public CarDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DirtLevel() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_EngineActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EngineStateChangeOverTs() { }

	[CompilerGenerated]
	public CarWheelData get_FlWheel() { }

	[CompilerGenerated]
	public CarWheelData get_FrWheel() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HandBrake() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasFreeCargoSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsAvailableToFlip() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsDrowned() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsHoodOpened() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsHornEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRented() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSirenEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsStuckInSurface() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsTrunkOpened() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsUnowned() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsWarped() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_LinearVelocity() { }

	[CompilerGenerated]
	public IPrimitiveData<CarMoveInputDescription> get_MoveInput() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector4> get_Orientation() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_OwnerPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<PlayerRoleDescription> get_OwnerRole() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ParkingOverTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_Position() { }

	[CompilerGenerated]
	public IPrimitiveData<RadioStationDescription> get_RadioStation() { }

	[CompilerGenerated]
	public ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> get_Seats() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SleepCounter() { }

	[CompilerGenerated]
	public CarSteeringData get_Steering() { }

	[CompilerGenerated]
	public CarTransmissionData get_Transmission() { }

	[CompilerGenerated]
	public BreachEntityData get_TrunkBreachData() { }

	[CompilerGenerated]
	public CarUpgradesSlotsData get_UpgradesSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleWaterStateDescription> get_WaterState() { }

}

