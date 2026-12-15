namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterDescription : MyEnumItem
{
	private sealed class HelicopterPhysics : IEquatable<HelicopterPhysics>
	{
		[CompilerGenerated]
		private readonly Vector3 <PivotToCenterOfMassOffsetInLocalSpace>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Vector3 <CenterOfMassToPivotOffsetInLocalSpace>k__BackingField; //Field offset: 0x1C
		[CompilerGenerated]
		private readonly Vector3 <CenterOfMassToWheelBaseCenterOffsetInLocalSpace>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IReadOnlyList<VehicleWheelDescription> <Wheels>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly float <Load>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private readonly float <EffectiveStaticModifierForForwardWheels>k__BackingField; //Field offset: 0x44
		[CompilerGenerated]
		private readonly float <EffectiveStaticModifierForBackwardWheels>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		private readonly float <EffectiveStaticLoadOnForwardWheel>k__BackingField; //Field offset: 0x4C
		[CompilerGenerated]
		private readonly float <EffectiveStaticLoadOnBackwardWheel>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private readonly float <EffectiveStaticMassOnForwardWheel>k__BackingField; //Field offset: 0x54
		[CompilerGenerated]
		private readonly float <EffectiveStaticMassOnBackwardWheel>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private readonly CompoundShape <ColliderShapeRelativeToCenterOfMass>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		private readonly Vector3 <BoundingBoxLocalPositionRelativeToCenterOfMass>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private readonly float <BoundingSphereRadius>k__BackingField; //Field offset: 0x74
		[CompilerGenerated]
		private readonly Vector3 <MainRotorLocalPositionRelativeToCenterOfMass>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		private readonly float <VerticalDistanceFromPivotToGroundInRest>k__BackingField; //Field offset: 0x84
		[CompilerGenerated]
		private readonly float <HeightFromGroundInRest>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private readonly float <VerticalLocalCenterFromGroundInRestRelativeToPivot>k__BackingField; //Field offset: 0x8C

		public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public float BoundingSphereRadius
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public Vector3 CenterOfMassToPivotOffsetInLocalSpace
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public CompoundShape ColliderShapeRelativeToCenterOfMass
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public float EffectiveStaticLoadOnBackwardWheel
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float EffectiveStaticLoadOnForwardWheel
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float EffectiveStaticMassOnBackwardWheel
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float EffectiveStaticMassOnForwardWheel
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float EffectiveStaticModifierForBackwardWheels
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float EffectiveStaticModifierForForwardWheels
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		private Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			private get { } //Length: 77
		}

		public float HeightFromGroundInRest
		{
			[CompilerGenerated]
			 get { } //Length: 9
			[CompilerGenerated]
			 set { } //Length: 9
		}

		public float Load
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public Vector3 MainRotorLocalPositionRelativeToCenterOfMass
		{
			[CompilerGenerated]
			 get { } //Length: 22
			[CompilerGenerated]
			 set { } //Length: 19
		}

		public Vector3 PivotToCenterOfMassOffsetInLocalSpace
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public float VerticalDistanceFromPivotToGroundInRest
		{
			[CompilerGenerated]
			 get { } //Length: 9
			[CompilerGenerated]
			 set { } //Length: 9
		}

		public float VerticalLocalCenterFromGroundInRestRelativeToPivot
		{
			[CompilerGenerated]
			 get { } //Length: 9
			[CompilerGenerated]
			 set { } //Length: 9
		}

		public IReadOnlyList<VehicleWheelDescription> Wheels
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public HelicopterPhysics(Vector3 PivotToCenterOfMassOffsetInLocalSpace, Vector3 CenterOfMassToPivotOffsetInLocalSpace, Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, IReadOnlyList<VehicleWheelDescription> Wheels, float Load, float EffectiveStaticModifierForForwardWheels, float EffectiveStaticModifierForBackwardWheels, float EffectiveStaticLoadOnForwardWheel, float EffectiveStaticLoadOnBackwardWheel, float EffectiveStaticMassOnForwardWheel, float EffectiveStaticMassOnBackwardWheel, CompoundShape ColliderShapeRelativeToCenterOfMass, Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, float BoundingSphereRadius, Vector3 MainRotorLocalPositionRelativeToCenterOfMass, float VerticalDistanceFromPivotToGroundInRest, float HeightFromGroundInRest, float VerticalLocalCenterFromGroundInRestRelativeToPivot) { }

		[CompilerGenerated]
		private HelicopterPhysics(HelicopterPhysics original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public HelicopterPhysics <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Vector3 PivotToCenterOfMassOffsetInLocalSpace, out Vector3 CenterOfMassToPivotOffsetInLocalSpace, out Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace, out IReadOnlyList<VehicleWheelDescription>& Wheels, out float Load, out float EffectiveStaticModifierForForwardWheels, out float EffectiveStaticModifierForBackwardWheels, out float EffectiveStaticLoadOnForwardWheel, out float EffectiveStaticLoadOnBackwardWheel, out float EffectiveStaticMassOnForwardWheel, out float EffectiveStaticMassOnBackwardWheel, out CompoundShape ColliderShapeRelativeToCenterOfMass, out Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass, out float BoundingSphereRadius, out Vector3 MainRotorLocalPositionRelativeToCenterOfMass, out float VerticalDistanceFromPivotToGroundInRest, out float HeightFromGroundInRest, out float VerticalLocalCenterFromGroundInRestRelativeToPivot) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HelicopterPhysics other) { }

		[CompilerGenerated]
		public Vector3 get_BoundingBoxLocalPositionRelativeToCenterOfMass() { }

		[CompilerGenerated]
		public float get_BoundingSphereRadius() { }

		[CompilerGenerated]
		public Vector3 get_CenterOfMassToPivotOffsetInLocalSpace() { }

		[CompilerGenerated]
		public Vector3 get_CenterOfMassToWheelBaseCenterOffsetInLocalSpace() { }

		[CompilerGenerated]
		public CompoundShape get_ColliderShapeRelativeToCenterOfMass() { }

		[CompilerGenerated]
		public float get_EffectiveStaticLoadOnBackwardWheel() { }

		[CompilerGenerated]
		public float get_EffectiveStaticLoadOnForwardWheel() { }

		[CompilerGenerated]
		public float get_EffectiveStaticMassOnBackwardWheel() { }

		[CompilerGenerated]
		public float get_EffectiveStaticMassOnForwardWheel() { }

		[CompilerGenerated]
		public float get_EffectiveStaticModifierForBackwardWheels() { }

		[CompilerGenerated]
		public float get_EffectiveStaticModifierForForwardWheels() { }

		[CompilerGenerated]
		[NullableContext(1)]
		private Type get_EqualityContract() { }

		[CompilerGenerated]
		public float get_HeightFromGroundInRest() { }

		[CompilerGenerated]
		public float get_Load() { }

		[CompilerGenerated]
		public Vector3 get_MainRotorLocalPositionRelativeToCenterOfMass() { }

		[CompilerGenerated]
		public Vector3 get_PivotToCenterOfMassOffsetInLocalSpace() { }

		[CompilerGenerated]
		public float get_VerticalDistanceFromPivotToGroundInRest() { }

		[CompilerGenerated]
		public float get_VerticalLocalCenterFromGroundInRestRelativeToPivot() { }

		[CompilerGenerated]
		public IReadOnlyList<VehicleWheelDescription> get_Wheels() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HelicopterPhysics left, HelicopterPhysics right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HelicopterPhysics left, HelicopterPhysics right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		private bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_BoundingBoxLocalPositionRelativeToCenterOfMass(Vector3 value) { }

		[CompilerGenerated]
		public void set_BoundingSphereRadius(float value) { }

		[CompilerGenerated]
		public void set_CenterOfMassToPivotOffsetInLocalSpace(Vector3 value) { }

		[CompilerGenerated]
		public void set_CenterOfMassToWheelBaseCenterOffsetInLocalSpace(Vector3 value) { }

		[CompilerGenerated]
		public void set_ColliderShapeRelativeToCenterOfMass(CompoundShape value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticLoadOnBackwardWheel(float value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticLoadOnForwardWheel(float value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticMassOnBackwardWheel(float value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticMassOnForwardWheel(float value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticModifierForBackwardWheels(float value) { }

		[CompilerGenerated]
		public void set_EffectiveStaticModifierForForwardWheels(float value) { }

		[CompilerGenerated]
		public void set_HeightFromGroundInRest(float value) { }

		[CompilerGenerated]
		public void set_Load(float value) { }

		[CompilerGenerated]
		public void set_MainRotorLocalPositionRelativeToCenterOfMass(Vector3 value) { }

		[CompilerGenerated]
		public void set_PivotToCenterOfMassOffsetInLocalSpace(Vector3 value) { }

		[CompilerGenerated]
		public void set_VerticalDistanceFromPivotToGroundInRest(float value) { }

		[CompilerGenerated]
		public void set_VerticalLocalCenterFromGroundInRestRelativeToPivot(float value) { }

		[CompilerGenerated]
		public void set_Wheels(IReadOnlyList<VehicleWheelDescription> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly Lazy<VehicleSeatsDescription> <SeatsDescriptionLazy>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<VehicleCollidersDescription> <CollidersDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<HelicopterRotorsDescription> <RotorsDescriptionFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<VehicleEngineDescription> <EngineFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<VehicleInteractDescription> <InteractFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<VehicleSuspensionDescription> <SuspensionFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<HelicopterChassisDescription> <ChassisFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly VehicleGroupType <GroupType>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<HelicopterSlotDescription> <HelicopterSlotFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly bool <AvailableOnStart>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private readonly int <CompensationCryptoCoins>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsRequired>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<HelicopterPhysicsDescription> <PhysicsDescriptionFunc>k__BackingField; //Field offset: 0x80
	private readonly Lazy<HelicopterPhysics> _helicopterPhysics; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Func<HelicopterHandlingDescription> <HandlingFunc>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Func<HelicopterWheelsBaseDescription> <WheelsBaseFunc>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Func<VehicleDrownPointsDescription> <DrownPointsFunc>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Func<HelicopterInteractionPointsDescription> <InteractionPointsDescriptionFunc>k__BackingField; //Field offset: 0xA8

	public bool AvailableOnStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleWheelDescription BlWheel
	{
		 get { } //Length: 133
	}

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
	{
		 get { } //Length: 107
	}

	public Vector3 BoundingBoxLocalPositionRelativeToPivot
	{
		 get { } //Length: 66
	}

	public Vector3 BoundingBoxSize
	{
		 get { } //Length: 66
	}

	public float BoundingSphereRadius
	{
		 get { } //Length: 82
	}

	public VehicleWheelDescription BrWheel
	{
		 get { } //Length: 133
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cryptoCoinsPrice", "imprisonmentYearsRequired"})]
	public ValueTuple<Int32, Int32> BuyParams
	{
		 get { } //Length: 81
	}

	public bool CanRefillCopAmmo
	{
		 get { } //Length: 8
	}

	public Vector3 CenterOfMassToPivotOffsetInLocalSpace
	{
		 get { } //Length: 107
	}

	public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace
	{
		 get { } //Length: 107
	}

	public HelicopterChassisDescription Chassis
	{
		 get { } //Length: 37
	}

	public Func<HelicopterChassisDescription> ChassisFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleCollidersDescription CollidersDescription
	{
		 get { } //Length: 37
	}

	public Func<VehicleCollidersDescription> CollidersDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CompoundShape ColliderShapeRelativeToCenterOfMass
	{
		 get { } //Length: 81
	}

	public CompoundShape ColliderShapeRelativeToPivot
	{
		 get { } //Length: 46
	}

	public int CompensationCryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VehicleSeatSlotDescription DriverSlot
	{
		 get { } //Length: 83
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

	public float EffectiveStaticLoadOnBackwardWheel
	{
		 get { } //Length: 82
	}

	public float EffectiveStaticLoadOnForwardWheel
	{
		 get { } //Length: 82
	}

	public float EffectiveStaticMassOnBackwardWheel
	{
		 get { } //Length: 82
	}

	public float EffectiveStaticMassOnForwardWheel
	{
		 get { } //Length: 82
	}

	public float EffectiveStaticModifierForBackwardWheels
	{
		 get { } //Length: 82
	}

	public float EffectiveStaticModifierForForwardWheels
	{
		 get { } //Length: 82
	}

	public VehicleEngineDescription Engine
	{
		 get { } //Length: 37
	}

	public Func<VehicleEngineDescription> EngineFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleWheelDescription FlWheel
	{
		 get { } //Length: 130
	}

	public VehicleWheelDescription FrWheel
	{
		 get { } //Length: 133
	}

	public CollidersDescription GarageSlotColliders
	{
		 get { } //Length: 51
	}

	public float Gravity
	{
		 get { } //Length: 50
	}

	public Vector3 GravityForce
	{
		 get { } //Length: 69
	}

	public VehicleGroupType GroupType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterHandlingDescription Handling
	{
		 get { } //Length: 40
	}

	public Func<HelicopterHandlingDescription> HandlingFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasSkinPrice
	{
		 get { } //Length: 8
	}

	public bool HasTrunk
	{
		 get { } //Length: 82
	}

	public float HeightFromGroundInRest
	{
		 get { } //Length: 85
	}

	public HelicopterSlotDescription HelicopterSlot
	{
		 get { } //Length: 37
	}

	public Func<HelicopterSlotDescription> HelicopterSlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TransformHitBoxDescription HitBox
	{
		 get { } //Length: 46
	}

	private HelicopterPhysics HP
	{
		private get { } //Length: 71
	}

	public int ImprisonmentYearsRequired
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Vector3 InertiaBoxShapeSize
	{
		 get { } //Length: 69
	}

	public VehicleInteractDescription Interact
	{
		 get { } //Length: 37
	}

	public Func<VehicleInteractDescription> InteractFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterInteractionPointsDescription InteractionPointsDescription
	{
		 get { } //Length: 40
	}

	public Func<HelicopterInteractionPointsDescription> InteractionPointsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float InvMass
	{
		 get { } //Length: 50
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Load
	{
		 get { } //Length: 82
	}

	public Vector3 LocalInvInertiaTensorCol0
	{
		 get { } //Length: 69
	}

	public Vector3 LocalInvInertiaTensorCol1
	{
		 get { } //Length: 69
	}

	public Vector3 LocalInvInertiaTensorCol2
	{
		 get { } //Length: 69
	}

	public Vector3 MainRotorLocalPositionRelativeToCenterOfMass
	{
		 get { } //Length: 110
	}

	public Vector3 MainRotorLocalPositionRelativeToPivot
	{
		 get { } //Length: 66
	}

	public float MaxLinearVelocity
	{
		 get { } //Length: 50
	}

	public HelicopterPhysicsDescription PhysicsDescription
	{
		 get { } //Length: 40
	}

	public Func<HelicopterPhysicsDescription> PhysicsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 PivotToCenterOfMassOffsetInLocalSpace
	{
		 get { } //Length: 107
	}

	public HelicopterRotorsDescription RotorsDescription
	{
		 get { } //Length: 37
	}

	public Func<HelicopterRotorsDescription> RotorsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats
	{
		 get { } //Length: 83
	}

	private VehicleSeatsDescription SeatsDescription
	{
		private get { } //Length: 68
	}

	public Lazy<VehicleSeatsDescription> SeatsDescriptionLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatTypeDescription SeatsType
	{
		 get { } //Length: 78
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

	public Vector3 TrunkLocalPosition
	{
		 get { } //Length: 69
	}

	public float VerticalDistanceFromPivotToGroundInRest
	{
		 get { } //Length: 85
	}

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot
	{
		 get { } //Length: 85
	}

	public IReadOnlyList<VehicleWheelDescription> Wheels
	{
		 get { } //Length: 81
	}

	public HelicopterWheelsBaseDescription WheelsBase
	{
		 get { } //Length: 40
	}

	public Func<HelicopterWheelsBaseDescription> WheelsBaseFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterDescription(string id, int index, Lazy<VehicleSeatsDescription> seatsDescriptionLazy, Func<VehicleCollidersDescription> collidersDescriptionFunc, Func<HelicopterRotorsDescription> rotorsDescriptionFunc, Func<HelicopterPhysicsDescription> physicsDescriptionFunc, Func<VehicleInteractDescription> interactFunc, VehicleGroupType groupType, Func<HelicopterHandlingDescription> handlingFunc, Func<HelicopterSlotDescription> helicopterSlotFunc, bool availableOnStart, int cryptoCoinsPrice, int imprisonmentYearsRequired, Func<HelicopterWheelsBaseDescription> wheelsBaseFunc, Func<VehicleSuspensionDescription> suspensionFunc, Func<HelicopterChassisDescription> chassisFunc, Func<HelicopterInteractionPointsDescription> interactionPointsDescriptionFunc, Func<VehicleDrownPointsDescription> drownPointsFunc, bool isHidden, Func<VehicleEngineDescription> engineFunc, int compensationCryptoCoins = 0) { }

	private HelicopterPhysics CalculateHelicopterPhysics() { }

	private Vector3 CalculatePivotToCenterOfMassOffsetInLocalSpace(HelicopterPhysicsDescription physicsDescription, HelicopterRotorsDescription rotorsDescription) { }

	[CompilerGenerated]
	public bool get_AvailableOnStart() { }

	public VehicleWheelDescription get_BlWheel() { }

	public Vector3 get_BoundingBoxLocalPositionRelativeToCenterOfMass() { }

	public Vector3 get_BoundingBoxLocalPositionRelativeToPivot() { }

	public Vector3 get_BoundingBoxSize() { }

	public float get_BoundingSphereRadius() { }

	public VehicleWheelDescription get_BrWheel() { }

	public ValueTuple<Int32, Int32> get_BuyParams() { }

	public bool get_CanRefillCopAmmo() { }

	public Vector3 get_CenterOfMassToPivotOffsetInLocalSpace() { }

	public Vector3 get_CenterOfMassToWheelBaseCenterOffsetInLocalSpace() { }

	public HelicopterChassisDescription get_Chassis() { }

	[CompilerGenerated]
	public Func<HelicopterChassisDescription> get_ChassisFunc() { }

	public VehicleCollidersDescription get_CollidersDescription() { }

	[CompilerGenerated]
	public Func<VehicleCollidersDescription> get_CollidersDescriptionFunc() { }

	public CompoundShape get_ColliderShapeRelativeToCenterOfMass() { }

	public CompoundShape get_ColliderShapeRelativeToPivot() { }

	[CompilerGenerated]
	public int get_CompensationCryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public VehicleSeatSlotDescription get_DriverSlot() { }

	public VehicleDrownPointsDescription get_DrownPoints() { }

	[CompilerGenerated]
	public Func<VehicleDrownPointsDescription> get_DrownPointsFunc() { }

	public float get_EffectiveStaticLoadOnBackwardWheel() { }

	public float get_EffectiveStaticLoadOnForwardWheel() { }

	public float get_EffectiveStaticMassOnBackwardWheel() { }

	public float get_EffectiveStaticMassOnForwardWheel() { }

	public float get_EffectiveStaticModifierForBackwardWheels() { }

	public float get_EffectiveStaticModifierForForwardWheels() { }

	public VehicleEngineDescription get_Engine() { }

	[CompilerGenerated]
	public Func<VehicleEngineDescription> get_EngineFunc() { }

	public VehicleWheelDescription get_FlWheel() { }

	public VehicleWheelDescription get_FrWheel() { }

	public CollidersDescription get_GarageSlotColliders() { }

	public float get_Gravity() { }

	public Vector3 get_GravityForce() { }

	[CompilerGenerated]
	public VehicleGroupType get_GroupType() { }

	public HelicopterHandlingDescription get_Handling() { }

	[CompilerGenerated]
	public Func<HelicopterHandlingDescription> get_HandlingFunc() { }

	public bool get_HasSkinPrice() { }

	public bool get_HasTrunk() { }

	public float get_HeightFromGroundInRest() { }

	public HelicopterSlotDescription get_HelicopterSlot() { }

	[CompilerGenerated]
	public Func<HelicopterSlotDescription> get_HelicopterSlotFunc() { }

	public TransformHitBoxDescription get_HitBox() { }

	private HelicopterPhysics get_HP() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsRequired() { }

	public Vector3 get_InertiaBoxShapeSize() { }

	public VehicleInteractDescription get_Interact() { }

	[CompilerGenerated]
	public Func<VehicleInteractDescription> get_InteractFunc() { }

	public HelicopterInteractionPointsDescription get_InteractionPointsDescription() { }

	[CompilerGenerated]
	public Func<HelicopterInteractionPointsDescription> get_InteractionPointsDescriptionFunc() { }

	public float get_InvMass() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	public float get_Load() { }

	public Vector3 get_LocalInvInertiaTensorCol0() { }

	public Vector3 get_LocalInvInertiaTensorCol1() { }

	public Vector3 get_LocalInvInertiaTensorCol2() { }

	public Vector3 get_MainRotorLocalPositionRelativeToCenterOfMass() { }

	public Vector3 get_MainRotorLocalPositionRelativeToPivot() { }

	public float get_MaxLinearVelocity() { }

	public HelicopterPhysicsDescription get_PhysicsDescription() { }

	[CompilerGenerated]
	public Func<HelicopterPhysicsDescription> get_PhysicsDescriptionFunc() { }

	public Vector3 get_PivotToCenterOfMassOffsetInLocalSpace() { }

	public HelicopterRotorsDescription get_RotorsDescription() { }

	[CompilerGenerated]
	public Func<HelicopterRotorsDescription> get_RotorsDescriptionFunc() { }

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> get_Seats() { }

	private VehicleSeatsDescription get_SeatsDescription() { }

	[CompilerGenerated]
	public Lazy<VehicleSeatsDescription> get_SeatsDescriptionLazy() { }

	public VehicleSeatTypeDescription get_SeatsType() { }

	public VehicleSuspensionDescription get_Suspension() { }

	[CompilerGenerated]
	public Func<VehicleSuspensionDescription> get_SuspensionFunc() { }

	public Vector3 get_TrunkLocalPosition() { }

	public float get_VerticalDistanceFromPivotToGroundInRest() { }

	public float get_VerticalLocalCenterFromGroundInRestRelativeToPivot() { }

	public IReadOnlyList<VehicleWheelDescription> get_Wheels() { }

	public HelicopterWheelsBaseDescription get_WheelsBase() { }

	[CompilerGenerated]
	public Func<HelicopterWheelsBaseDescription> get_WheelsBaseFunc() { }

}

