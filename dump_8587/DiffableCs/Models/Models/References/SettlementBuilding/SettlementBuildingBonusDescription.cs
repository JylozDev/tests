namespace Models.References.SettlementBuilding;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class SettlementBuildingBonusDescription
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__62_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__63_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__64_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__65_0; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__67_0; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__68_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<LocationDescription> <>9__69_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal LocationDescription <CreateChargedCargoesWithCollectRewardBonuses>b__68_0() { }

		internal LocationDescription <CreateDefensePoints>b__65_0() { }

		internal LocationDescription <CreateEmptyBonus>b__62_0() { }

		internal LocationDescription <CreateEquipmentDiscount>b__64_0() { }

		internal LocationDescription <CreateImprovedCargoExchange>b__67_0() { }

		internal LocationDescription <CreateWeaponDiscount>b__63_0() { }

		internal LocationDescription <CreateWorkbenchesSpeedModifierBonuses>b__69_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		[Nullable(0)]
		public CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		internal CargoChargeWorkbenchTypeDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly float <WeaponDiscount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <EquipmentDiscount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <ChargedCargoCollectBonusRewardProbability>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly SettlementBuildingDefensePointsBonusDescription <DefensePoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<LocationDescription> <LocationFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<CargoDescription>> <ImprovedCargoesToExchangeLazy>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <CargoChargeCollectRewardBonusWorkbenchTypeFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Lazy<Dictionary`2<CargoProductionWorkbenchDescription, Single>> <CargoProductionWorkbenchesSpeedModifierLazy>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Lazy<Dictionary`2<CargoChargeWorkbenchTypeDescription, Single>> <CargoChargeWorkbenchesSpeedModifiersLazy>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<Dictionary`2<CargoWorkbenchTypeDescription, Single>> <CargoOpenWorkbenchesSpeedModifiersLazy>k__BackingField; //Field offset: 0x50

	public CargoChargeWorkbenchTypeDescription CargoChargeCollectRewardBonusWorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> CargoChargeCollectRewardBonusWorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoChargeWorkbenchTypeDescription, Single> CargoChargeWorkbenchesSpeedModifiers
	{
		 get { } //Length: 68
	}

	public Lazy<Dictionary`2<CargoChargeWorkbenchTypeDescription, Single>> CargoChargeWorkbenchesSpeedModifiersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoWorkbenchTypeDescription, Single> CargoOpenWorkbenchesSpeedModifiers
	{
		 get { } //Length: 68
	}

	public Lazy<Dictionary`2<CargoWorkbenchTypeDescription, Single>> CargoOpenWorkbenchesSpeedModifiersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<CargoProductionWorkbenchDescription, Single> CargoProductionWorkbenchesSpeedModifier
	{
		 get { } //Length: 68
	}

	public Lazy<Dictionary`2<CargoProductionWorkbenchDescription, Single>> CargoProductionWorkbenchesSpeedModifierLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float ChargedCargoCollectBonusRewardProbability
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	[Nullable(2)]
	public SettlementBuildingDefensePointsBonusDescription DefensePoints
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public float EquipmentDiscount
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool HasCargoChargeCollectRewardBonus
	{
		 get { } //Length: 80
	}

	public bool HasCargoChargeWorkbenchesSpeedModifiers
	{
		 get { } //Length: 182
	}

	public bool HasCargoOpenWorkbenchesSpeedModifiers
	{
		 get { } //Length: 182
	}

	public bool HasCargoProductionWorkbenchesSpeedModifier
	{
		 get { } //Length: 182
	}

	public bool HasDefensePoints
	{
		 get { } //Length: 9
	}

	public bool HasEquipmentDiscount
	{
		 get { } //Length: 15
	}

	public bool HasImprovedCargoesToExchange
	{
		 get { } //Length: 169
	}

	public bool HasSpecificLocation
	{
		 get { } //Length: 43
	}

	public bool HasWeaponDiscount
	{
		 get { } //Length: 15
	}

	public HashSet<CargoDescription> ImprovedCargoesToExchange
	{
		 get { } //Length: 68
	}

	public Lazy<HashSet`1<CargoDescription>> ImprovedCargoesToExchangeLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationDescription LocationDescription
	{
		 get { } //Length: 37
	}

	public Func<LocationDescription> LocationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float WeaponDiscount
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public SettlementBuildingBonusDescription(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, SettlementBuildingDefensePointsBonusDescription defensePoints, Func<LocationDescription> locationFunc, Lazy<HashSet`1<CargoDescription>> improvedCargoesToExchangeLazy, Func<CargoChargeWorkbenchTypeDescription> cargoChargeCollectRewardBonusWorkbenchTypeFunc, Lazy<Dictionary`2<CargoProductionWorkbenchDescription, Single>> cargoProductionWorkbenchesSpeedModifierLazy, Lazy<Dictionary`2<CargoChargeWorkbenchTypeDescription, Single>> cargoChargeWorkbenchesSpeedModifiersLazy, Lazy<Dictionary`2<CargoWorkbenchTypeDescription, Single>> cargoOpenWorkbenchesSpeedModifiersLazy) { }

	public static SettlementBuildingBonusDescription CreateChargedCargoesWithCollectRewardBonuses(CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, float chargedCargoCollectBonusRewardProbability) { }

	public static SettlementBuildingBonusDescription CreateDefensePoints(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints) { }

	public static SettlementBuildingBonusDescription CreateEmptyBonus() { }

	public static SettlementBuildingBonusDescription CreateEquipmentDiscount(float equipmentDiscount) { }

	public static SettlementBuildingBonusDescription CreateImprovedCargoExchange(HashSet<CargoDescription> improvedCargoesToExchange) { }

	public static SettlementBuildingBonusDescription CreateSpecificLocation(Func<LocationDescription> locationFunc) { }

	public static SettlementBuildingBonusDescription CreateWeaponDiscount(float weaponDiscount) { }

	public static SettlementBuildingBonusDescription CreateWorkbenchesSpeedModifierBonuses(Dictionary<CargoProductionWorkbenchDescription, Single> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, Single> cargoChargeWorkbenchesSpeedModifier, Dictionary<CargoWorkbenchTypeDescription, Single> cargoOpenWorkbenchesSpeedModifier) { }

	public CargoChargeWorkbenchTypeDescription get_CargoChargeCollectRewardBonusWorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_CargoChargeCollectRewardBonusWorkbenchTypeFunc() { }

	public Dictionary<CargoChargeWorkbenchTypeDescription, Single> get_CargoChargeWorkbenchesSpeedModifiers() { }

	[CompilerGenerated]
	public Lazy<Dictionary`2<CargoChargeWorkbenchTypeDescription, Single>> get_CargoChargeWorkbenchesSpeedModifiersLazy() { }

	public Dictionary<CargoWorkbenchTypeDescription, Single> get_CargoOpenWorkbenchesSpeedModifiers() { }

	[CompilerGenerated]
	public Lazy<Dictionary`2<CargoWorkbenchTypeDescription, Single>> get_CargoOpenWorkbenchesSpeedModifiersLazy() { }

	public Dictionary<CargoProductionWorkbenchDescription, Single> get_CargoProductionWorkbenchesSpeedModifier() { }

	[CompilerGenerated]
	public Lazy<Dictionary`2<CargoProductionWorkbenchDescription, Single>> get_CargoProductionWorkbenchesSpeedModifierLazy() { }

	[CompilerGenerated]
	public float get_ChargedCargoCollectBonusRewardProbability() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SettlementBuildingDefensePointsBonusDescription get_DefensePoints() { }

	[CompilerGenerated]
	public float get_EquipmentDiscount() { }

	public bool get_HasCargoChargeCollectRewardBonus() { }

	public bool get_HasCargoChargeWorkbenchesSpeedModifiers() { }

	public bool get_HasCargoOpenWorkbenchesSpeedModifiers() { }

	public bool get_HasCargoProductionWorkbenchesSpeedModifier() { }

	public bool get_HasDefensePoints() { }

	public bool get_HasEquipmentDiscount() { }

	public bool get_HasImprovedCargoesToExchange() { }

	public bool get_HasSpecificLocation() { }

	public bool get_HasWeaponDiscount() { }

	public HashSet<CargoDescription> get_ImprovedCargoesToExchange() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<CargoDescription>> get_ImprovedCargoesToExchangeLazy() { }

	public LocationDescription get_LocationDescription() { }

	[CompilerGenerated]
	public Func<LocationDescription> get_LocationFunc() { }

	[CompilerGenerated]
	public float get_WeaponDiscount() { }

	private static SettlementBuildingBonusDescription New(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, SettlementBuildingDefensePointsBonusDescription defensePoints, Func<LocationDescription> locationFunc, HashSet<CargoDescription> improvedCargoesToExchange, CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, Dictionary<CargoProductionWorkbenchDescription, Single> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, Single> cargoChargeWorkbenchesSpeedModifiers, Dictionary<CargoWorkbenchTypeDescription, Single> cargoOpenWorkbenchesSpeedModifiers) { }

}

