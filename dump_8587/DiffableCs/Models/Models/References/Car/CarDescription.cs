namespace Models.References.Car;

[BinarySerializable]
public class CarDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<VehicleSeatsDescription> <SeatsFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<VehicleCollidersDescription> <CollidersDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<CarSteeringDescription> <SteeringFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CarTireFrictionDescription> <TireFrictionFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<VehicleSuspensionDescription> <SuspensionFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<CarTransmissionDescription> <TransmissionFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<VehicleInteractDescription> <InteractFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<CarSlotDescription> <CarSlotFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<CarPhysicsDragDescription> <PhysicsDragFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<CarPhysicsDescription> <PhysicsDescriptionFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<CarBonnetToTrunkCollisionDescription> <BonnetToTrunkCollisionDescriptionFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<CarWheelsBaseDescription> <WheelsBaseDescriptionFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<CarHandlingDescription> <HandlingDescriptionFunc>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Func<CarInteractionPointsDescription> <InteractionPointsDescriptionFunc>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Func<CarBurnoutDescription> <BurnoutFunc>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Func<CarUpgradesDescription> <UpgradesFunc>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Func<VehicleDrownPointsDescription> <DrownPointsFunc>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Func<VehicleEngineDescription> <EngineFunc>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Func<PoliceCarTrunkDescription> <PoliceCarTrunkFunc>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly bool <AvailableOnStart>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly int <CompensationCryptoCoins>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsRequired>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private readonly VehicleGroupType <GroupType>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0xC9
	private CarPhysics _physics; //Field offset: 0xD0
	private CarHandling _handling; //Field offset: 0xD8
	private CarWheels _wheels; //Field offset: 0xE0

	public bool AvailableOnStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarBonnetToTrunkCollisionDescription BonnetToTrunkCollisionDescription
	{
		 get { } //Length: 37
	}

	public Func<CarBonnetToTrunkCollisionDescription> BonnetToTrunkCollisionDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarBurnoutDescription Burnout
	{
		 get { } //Length: 40
	}

	public Func<CarBurnoutDescription> BurnoutFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cryptoCoinsPrice", "imprisonmentYearsRequired"})]
	public ValueTuple<Int32, Int32> BuyParams
	{
		 get { } //Length: 87
	}

	public bool CanRefillCopAmmo
	{
		 get { } //Length: 11
	}

	public bool CanTurnAnotherCarWheelsInBonnetToTrunkCollision
	{
		 get { } //Length: 46
	}

	public CarSlotDescription CarSlot
	{
		 get { } //Length: 37
	}

	public Func<CarSlotDescription> CarSlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<VehicleCollidersDescription> CollidersDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CompensationCryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public VehicleSeatSlotDescription DriverSlot
	{
		 get { } //Length: 51
	}

	public VehicleDrownPointsDescription DrownPoints
	{
		 get { } //Length: 40
	}

	public Func<VehicleDrownPointsDescription> DrownPointsFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleEngineDescription Engine
	{
		 get { } //Length: 40
	}

	public Func<VehicleEngineDescription> EngineFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleGroupType GroupType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarHandling Handling
	{
		 get { } //Length: 162
	}

	public Func<CarHandlingDescription> HandlingDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasSiren
	{
		 get { } //Length: 11
	}

	public bool HasSkinPrice
	{
		 get { } //Length: 11
	}

	public bool HasTrunk
	{
		 get { } //Length: 140
	}

	public bool HasUpgradesSlots
	{
		 get { } //Length: 46
	}

	public InteractDescription HoodInteractDescription
	{
		 get { } //Length: 49
	}

	public Vector3 HoodLocalPosition
	{
		 get { } //Length: 69
	}

	public int ImprisonmentYearsRequired
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public VehicleInteractDescription Interact
	{
		 get { } //Length: 37
	}

	public InteractDescription InteractDescription
	{
		 get { } //Length: 49
	}

	public Func<VehicleInteractDescription> InteractFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarInteractionPointsDescription InteractionPointsDescription
	{
		 get { } //Length: 40
	}

	public Func<CarInteractionPointsDescription> InteractionPointsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarPhysics Physics
	{
		 get { } //Length: 255
	}

	public Func<CarPhysicsDescription> PhysicsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarPhysicsDragDescription PhysicsDrag
	{
		 get { } //Length: 37
	}

	public Func<CarPhysicsDragDescription> PhysicsDragFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PoliceCarTrunkDescription PoliceCarTrunk
	{
		 get { } //Length: 40
	}

	public Func<PoliceCarTrunkDescription> PoliceCarTrunkFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats
	{
		 get { } //Length: 51
	}

	public Func<VehicleSeatsDescription> SeatsFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatTypeDescription SeatsType
	{
		 get { } //Length: 46
	}

	public CarSteeringDescription Steering
	{
		 get { } //Length: 37
	}

	public Func<CarSteeringDescription> SteeringFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSuspensionDescription Suspension
	{
		 get { } //Length: 37
	}

	public Func<VehicleSuspensionDescription> SuspensionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTireFrictionDescription TireFriction
	{
		 get { } //Length: 37
	}

	public Func<CarTireFrictionDescription> TireFrictionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTransmissionDescription Transmission
	{
		 get { } //Length: 37
	}

	public Func<CarTransmissionDescription> TransmissionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription TrunkInteractDescription
	{
		 get { } //Length: 49
	}

	public Vector3 TrunkLocalPosition
	{
		 get { } //Length: 69
	}

	public InteractDescription UndercarriageInteractDescription
	{
		 get { } //Length: 49
	}

	public Vector3 UndercarriageLocalPosition
	{
		 get { } //Length: 69
	}

	public CarUpgradesDescription Upgrades
	{
		 get { } //Length: 40
	}

	public Func<CarUpgradesDescription> UpgradesFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarWheels Wheels
	{
		 get { } //Length: 383
	}

	public Func<CarWheelsBaseDescription> WheelsBaseDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool WheelsCanBeTurnedInBonnetToTrunkCollision
	{
		 get { } //Length: 46
	}

	public CarDescription(string id, int index, Func<VehicleSeatsDescription> seatsFunc, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<CarSteeringDescription> steeringFunc, Func<CarTireFrictionDescription> tireFrictionFunc, Func<VehicleSuspensionDescription> suspensionFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<CarTransmissionDescription> transmissionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<CarSlotDescription> carSlotFunc, Func<CarPhysicsDragDescription> physicsDragFunc, Func<CarPhysicsDescription> physicsDescriptionFunc, Func<CarBonnetToTrunkCollisionDescription> bonnetToTrunkCollisionDescriptionFunc, Func<CarWheelsBaseDescription> wheelsBaseDescriptionFunc, Func<CarHandlingDescription> handlingDescriptionFunc, Func<CarInteractionPointsDescription> interactionPointsDescriptionFunc, Func<CarBurnoutDescription> burnoutFunc, Func<CarUpgradesDescription> upgradesFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, Func<PoliceCarTrunkDescription> policeCarTrunkFunc = null, int compensationCryptoCoins = 0) { }

	[CompilerGenerated]
	public bool get_AvailableOnStart() { }

	public CarBonnetToTrunkCollisionDescription get_BonnetToTrunkCollisionDescription() { }

	[CompilerGenerated]
	public Func<CarBonnetToTrunkCollisionDescription> get_BonnetToTrunkCollisionDescriptionFunc() { }

	public CarBurnoutDescription get_Burnout() { }

	[CompilerGenerated]
	public Func<CarBurnoutDescription> get_BurnoutFunc() { }

	public ValueTuple<Int32, Int32> get_BuyParams() { }

	public bool get_CanRefillCopAmmo() { }

	public bool get_CanTurnAnotherCarWheelsInBonnetToTrunkCollision() { }

	public CarSlotDescription get_CarSlot() { }

	[CompilerGenerated]
	public Func<CarSlotDescription> get_CarSlotFunc() { }

	[CompilerGenerated]
	public Func<VehicleCollidersDescription> get_CollidersDescriptionFunc() { }

	[CompilerGenerated]
	public int get_CompensationCryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public VehicleSeatSlotDescription get_DriverSlot() { }

	public VehicleDrownPointsDescription get_DrownPoints() { }

	[CompilerGenerated]
	public Func<VehicleDrownPointsDescription> get_DrownPointsFunc() { }

	public VehicleEngineDescription get_Engine() { }

	[CompilerGenerated]
	public Func<VehicleEngineDescription> get_EngineFunc() { }

	[CompilerGenerated]
	public VehicleGroupType get_GroupType() { }

	public CarHandling get_Handling() { }

	[CompilerGenerated]
	public Func<CarHandlingDescription> get_HandlingDescriptionFunc() { }

	public bool get_HasSiren() { }

	public bool get_HasSkinPrice() { }

	public bool get_HasTrunk() { }

	public bool get_HasUpgradesSlots() { }

	public InteractDescription get_HoodInteractDescription() { }

	public Vector3 get_HoodLocalPosition() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsRequired() { }

	public VehicleInteractDescription get_Interact() { }

	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Func<VehicleInteractDescription> get_InteractFunc() { }

	public CarInteractionPointsDescription get_InteractionPointsDescription() { }

	[CompilerGenerated]
	public Func<CarInteractionPointsDescription> get_InteractionPointsDescriptionFunc() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	public CarPhysics get_Physics() { }

	[CompilerGenerated]
	public Func<CarPhysicsDescription> get_PhysicsDescriptionFunc() { }

	public CarPhysicsDragDescription get_PhysicsDrag() { }

	[CompilerGenerated]
	public Func<CarPhysicsDragDescription> get_PhysicsDragFunc() { }

	public PoliceCarTrunkDescription get_PoliceCarTrunk() { }

	[CompilerGenerated]
	public Func<PoliceCarTrunkDescription> get_PoliceCarTrunkFunc() { }

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> get_Seats() { }

	[CompilerGenerated]
	public Func<VehicleSeatsDescription> get_SeatsFunc() { }

	public VehicleSeatTypeDescription get_SeatsType() { }

	public CarSteeringDescription get_Steering() { }

	[CompilerGenerated]
	public Func<CarSteeringDescription> get_SteeringFunc() { }

	public VehicleSuspensionDescription get_Suspension() { }

	[CompilerGenerated]
	public Func<VehicleSuspensionDescription> get_SuspensionFunc() { }

	public CarTireFrictionDescription get_TireFriction() { }

	[CompilerGenerated]
	public Func<CarTireFrictionDescription> get_TireFrictionFunc() { }

	public CarTransmissionDescription get_Transmission() { }

	[CompilerGenerated]
	public Func<CarTransmissionDescription> get_TransmissionFunc() { }

	public InteractDescription get_TrunkInteractDescription() { }

	public Vector3 get_TrunkLocalPosition() { }

	public InteractDescription get_UndercarriageInteractDescription() { }

	public Vector3 get_UndercarriageLocalPosition() { }

	public CarUpgradesDescription get_Upgrades() { }

	[CompilerGenerated]
	public Func<CarUpgradesDescription> get_UpgradesFunc() { }

	public CarWheels get_Wheels() { }

	[CompilerGenerated]
	public Func<CarWheelsBaseDescription> get_WheelsBaseDescriptionFunc() { }

	public bool get_WheelsCanBeTurnedInBonnetToTrunkCollision() { }

}

