namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass327_0
	{
		public InventoryItemDescription <>4__this; //Field offset: 0x10
		public int basePrice; //Field offset: 0x18

		public <>c__DisplayClass327_0() { }

		internal int <.ctor>b__0() { }

		internal int <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private readonly InventoryItemType <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryItemCellsSize <CellsSize>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <StackSize>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsStackable>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Func<UsableItemDescription> <UsableItemFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<ThrowableItemDescription> <ThrowableItemFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<ArmorDescription> <ArmorFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<WeaponDescription> <WeaponFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <InventoryLines>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <IsBackpack>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly int <PocketCount>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly bool <IsBelt>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly Func<AmmoDescription> <AmmoFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly bool <IsKey>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<Int32> <BasePriceFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<InventoryItemSellPriceModifier> <SellPriceModifierFunc>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly Func<Int32> <SellPriceFunc>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly int <Durability>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly bool <HasDurability>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly bool <IsSellAvailable>k__BackingField; //Field offset: 0x95
	[CompilerGenerated]
	private readonly Func<CarSlotDescription> <CarFunc>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Func<HelicopterSlotDescription> <HelicopterFunc>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Func<MainBuildingDescription> <MainBuildingDescriptionFunc>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Func<CompoundWallDescription> <CompoundWallDescriptionFunc>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Func<OutbuildingDescription> <OutbuildingDescriptionFunc>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly Func<CollectionTableDescription> <CollectionTableFunc>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchDescription> <CargoOpenWorkbenchDescriptionFunc>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly Func<CargoExchangeWorkbenchDescription> <CargoExchangeWorkbenchDescriptionFunc>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchDescription> <CargoChargeWorkbenchDescriptionFunc>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly Func<StorageDescription> <StorageDescriptionFunc>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly Func<ShelvingDescription> <ShelvingDescriptionFunc>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchUpgradeDescription> <CargoOpenWorkbenchUpgradeDescriptionFunc>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly Func<CargoExchangeWorkbenchUpgradeDescription> <CargoExchangeWorkbenchUpgradeDescriptionFunc>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly Func<CollectionTableUpgradeSlotDescription> <CollectionTableUpgradeSlotDescriptionFunc>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly Func<MoneyWorkbenchUpgradeDescription> <MoneyWorkbenchUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly Func<AlarmCarUpgradeDescription> <AlarmCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly Func<PoliceRadioCarUpgradeDescription> <PoliceRadioCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly Func<HornCarUpgradeDescription> <HornCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly Func<EcuCarUpgradeDescription> <EcuCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly Func<TurbochargerCarUpgradeDescription> <TurbochargerCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly Func<EngineCoolingCarUpgradeDescription> <EngineCoolingCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly Func<NitroCarUpgradeDescription> <NitroCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly Func<SuspensionCarUpgradeDescription> <SuspensionCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly Func<SteeringRackCarUpgradeDescription> <SteeringRackCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly Func<TrunkInventoryCarUpgradeDescription> <TrunkInventoryCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly Func<TrunkCargoInventoryCarUpgradeDescription> <TrunkCargoInventoryCarUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly Func<CumulativeItemDescription> <CumulativeItemDescriptionFunc>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly Func<DefenseBlockDefenseModuleDescription> <DefenseBlockDefenseModuleDescriptionFunc>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly Func<DefenseBlockSpecialModuleDescription> <DefenseBlockSpecialModuleDescriptionFunc>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly Func<PlotBuildingDecoderDescription> <PlotBuildingDecoderDescriptionFunc>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly Func<FirstAidCabinetDescription> <FirstAidCabinetDescriptionFunc>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly Func<BillOfSaleDescription> <BillOfSaleDescriptionFunc>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly Func<PoliceBadgeDescription> <PoliceBadgeDescriptionFunc>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly Func<CargoProductionWorkbenchDescription> <CargoProductionWorkbenchDescriptionFunc>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> <CargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchSpeedupUpgradeDescription> <CargoChargeWorkbenchSpeedupUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly Func<CryptoWorkbenchDescription> <CryptoWorkbenchDescriptionFunc>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly Func<VideoCardDescription> <VideoCardDescriptionFunc>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly Func<CryptoWorkbenchEfficiencyUpgradeDescription> <CryptoWorkbenchEfficiencyUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly Func<CryptoWorkbenchSpeedupUpgradeDescription> <CryptoWorkbenchSpeedupUpgradeDescriptionFunc>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly Func<RouletteChipDescription> <RouletteChipDescriptionFunc>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly Func<BoltCutterDescription> <BoltCutterDescriptionFunc>k__BackingField; //Field offset: 0x1E0

	public AlarmCarUpgradeDescription AlarmCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<AlarmCarUpgradeDescription> AlarmCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AmmoDescription Ammo
	{
		 get { } //Length: 37
	}

	public Func<AmmoDescription> AmmoFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ArmorDescription Armor
	{
		 get { } //Length: 37
	}

	public Func<ArmorDescription> ArmorFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int BasePrice
	{
		 get { } //Length: 37
	}

	public Func<Int32> BasePriceFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BillOfSaleDescription BillOfSaleDescription
	{
		 get { } //Length: 40
	}

	public Func<BillOfSaleDescription> BillOfSaleDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BoltCutterDescription BoltCutterDescription
	{
		 get { } //Length: 40
	}

	public Func<BoltCutterDescription> BoltCutterDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarSlotDescription Car
	{
		 get { } //Length: 40
	}

	public Func<CarSlotDescription> CarFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoChargeWorkbenchDescription CargoChargeWorkbenchDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoChargeWorkbenchDescription> CargoChargeWorkbenchDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoChargeWorkbenchSpeedupUpgradeDescription CargoChargeWorkbenchSpeedupUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoChargeWorkbenchSpeedupUpgradeDescription> CargoChargeWorkbenchSpeedupUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoExchangeWorkbenchDescription CargoExchangeWorkbenchDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoExchangeWorkbenchDescription> CargoExchangeWorkbenchDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoExchangeWorkbenchUpgradeDescription CargoExchangeWorkbenchUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoExchangeWorkbenchUpgradeDescription> CargoExchangeWorkbenchUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoOpenWorkbenchDescription CargoOpenWorkbenchDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoOpenWorkbenchDescription> CargoOpenWorkbenchDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoOpenWorkbenchUpgradeDescription CargoOpenWorkbenchUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoOpenWorkbenchUpgradeDescription> CargoOpenWorkbenchUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoProductionWorkbenchDescription CargoProductionWorkbenchDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoProductionWorkbenchResultWeightsUpgradeDescription CargoProductionWorkbenchResultWeightsUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> CargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICarUpgradeDescription CarUpgradeDescription
	{
		 get { } //Length: 619
	}

	public CarUpgradesHolderTypeDescription CarUpgradesHolderTypeDescription
	{
		 get { } //Length: 203
	}

	public InventoryItemCellsSize CellsSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableDescription CollectionTable
	{
		 get { } //Length: 40
	}

	public Func<CollectionTableDescription> CollectionTableFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CollectionTableUpgradeSlotDescription CollectionTableUpgradeSlotDescription
	{
		 get { } //Length: 40
	}

	public Func<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompoundWallDescription CompoundWallDescription
	{
		 get { } //Length: 40
	}

	public Func<CompoundWallDescription> CompoundWallDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CryptoWorkbenchDescription CryptoWorkbenchDescription
	{
		 get { } //Length: 40
	}

	public Func<CryptoWorkbenchDescription> CryptoWorkbenchDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CryptoWorkbenchEfficiencyUpgradeDescription CryptoWorkbenchEfficiencyUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CryptoWorkbenchEfficiencyUpgradeDescription> CryptoWorkbenchEfficiencyUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CryptoWorkbenchSpeedupUpgradeDescription CryptoWorkbenchSpeedupUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<CryptoWorkbenchSpeedupUpgradeDescription> CryptoWorkbenchSpeedupUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CumulativeItemDescription CumulativeItemDescription
	{
		 get { } //Length: 40
	}

	public Func<CumulativeItemDescription> CumulativeItemDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DefenseBlockDefenseModuleDescription DefenseBlockDefenseModuleDescription
	{
		 get { } //Length: 40
	}

	public Func<DefenseBlockDefenseModuleDescription> DefenseBlockDefenseModuleDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DefenseBlockSpecialModuleDescription DefenseBlockSpecialModuleDescription
	{
		 get { } //Length: 40
	}

	public Func<DefenseBlockSpecialModuleDescription> DefenseBlockSpecialModuleDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Durability
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public EcuCarUpgradeDescription EcuCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<EcuCarUpgradeDescription> EcuCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EngineCoolingCarUpgradeDescription EngineCoolingCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FirstAidCabinetDescription FirstAidCabinetDescription
	{
		 get { } //Length: 40
	}

	public Func<FirstAidCabinetDescription> FirstAidCabinetDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasArmorOrAmmo
	{
		 get { } //Length: 103
	}

	public bool HasCumulativePoints
	{
		 get { } //Length: 52
	}

	public bool HasDurability
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HelicopterSlotDescription Helicopter
	{
		 get { } //Length: 40
	}

	public Func<HelicopterSlotDescription> HelicopterFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HornCarUpgradeDescription HornCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<HornCarUpgradeDescription> HornCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int InventoryLines
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsAmmo
	{
		 get { } //Length: 49
	}

	public bool IsBackpack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBelt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBoltCutter
	{
		 get { } //Length: 52
	}

	public bool IsCar
	{
		 get { } //Length: 52
	}

	public bool IsConsumable
	{
		 get { } //Length: 8
	}

	public bool IsDecoder
	{
		 get { } //Length: 52
	}

	public bool IsEquip
	{
		 get { } //Length: 117
	}

	public bool IsEquipNotWeapon
	{
		 get { } //Length: 77
	}

	public bool IsHelicopter
	{
		 get { } //Length: 52
	}

	public bool IsKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPocketItem
	{
		 get { } //Length: 103
	}

	public bool IsPoliceBadge
	{
		 get { } //Length: 52
	}

	public bool IsRouletteChip
	{
		 get { } //Length: 52
	}

	public bool IsSellAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsStackable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsThrowable
	{
		 get { } //Length: 49
	}

	public bool IsUsable
	{
		 get { } //Length: 49
	}

	public bool IsVest
	{
		 get { } //Length: 49
	}

	public bool IsWeapon
	{
		 get { } //Length: 49
	}

	public MainBuildingDescription MainBuildingDescription
	{
		 get { } //Length: 40
	}

	public Func<MainBuildingDescription> MainBuildingDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MoneyWorkbenchUpgradeDescription MoneyWorkbenchUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<MoneyWorkbenchUpgradeDescription> MoneyWorkbenchUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NitroCarUpgradeDescription NitroCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<NitroCarUpgradeDescription> NitroCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OutbuildingDescription OutbuildingDescription
	{
		 get { } //Length: 40
	}

	public Func<OutbuildingDescription> OutbuildingDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlotBuildingDecoderDescription PlotBuildingDecoderDescription
	{
		 get { } //Length: 40
	}

	public Func<PlotBuildingDecoderDescription> PlotBuildingDecoderDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int PocketCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PoliceBadgeDescription PoliceBadgeDescription
	{
		 get { } //Length: 40
	}

	public Func<PoliceBadgeDescription> PoliceBadgeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PoliceRadioCarUpgradeDescription PoliceRadioCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<PoliceRadioCarUpgradeDescription> PoliceRadioCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RouletteChipDescription RouletteChipDescription
	{
		 get { } //Length: 40
	}

	public Func<RouletteChipDescription> RouletteChipDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SellPrice
	{
		 get { } //Length: 40
	}

	public Func<Int32> SellPriceFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemSellPriceModifier SellPriceModifier
	{
		 get { } //Length: 40
	}

	public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShelvingDescription ShelvingDescription
	{
		 get { } //Length: 40
	}

	public Func<ShelvingDescription> ShelvingDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int StackSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SteeringRackCarUpgradeDescription SteeringRackCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StorageDescription StorageDescription
	{
		 get { } //Length: 40
	}

	public Func<StorageDescription> StorageDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SuspensionCarUpgradeDescription SuspensionCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ThrowableItemDescription ThrowableItem
	{
		 get { } //Length: 37
	}

	public Func<ThrowableItemDescription> ThrowableItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TrunkCargoInventoryCarUpgradeDescription TrunkCargoInventoryCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TrunkInventoryCarUpgradeDescription TrunkInventoryCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<TrunkInventoryCarUpgradeDescription> TrunkInventoryCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TurbochargerCarUpgradeDescription TurbochargerCarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public Func<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemType Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UsableItemDescription UsableItem
	{
		 get { } //Length: 37
	}

	public Func<UsableItemDescription> UsableItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VideoCardDescription VideoCardDescription
	{
		 get { } //Length: 40
	}

	public Func<VideoCardDescription> VideoCardDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponDescription Weapon
	{
		 get { } //Length: 37
	}

	public Func<WeaponDescription> WeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription(string id, int index, InventoryItemType type, InventoryItemCellsSize cellsSize, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc, int stackSize, RarityItem rarity, bool isSellAvailable, int inventoryLines, int pocketCount, bool isKey, int durability, Func<UsableItemDescription> usableItemFunc, Func<ThrowableItemDescription> throwableItemFunc, Func<ArmorDescription> armorFunc, Func<WeaponDescription> weaponFunc, Func<AmmoDescription> ammoFunc, Func<CarSlotDescription> carFunc, Func<HelicopterSlotDescription> helicopterFunc, Func<MainBuildingDescription> mainBuildingDescriptionFunc, Func<CompoundWallDescription> compoundWallDescriptionFunc, Func<OutbuildingDescription> outbuildingDescriptionFunc, Func<CollectionTableDescription> collectionTableFunc, Func<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptionFunc, Func<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptionFunc, Func<CargoChargeWorkbenchDescription> cargoChargeWorkbenchDescriptionFunc, Func<StorageDescription> storageDescriptionFunc, Func<ShelvingDescription> shelvingDescriptionFunc, Func<CargoOpenWorkbenchUpgradeDescription> cargoOpenWorkbenchUpgradeDescriptionFunc, Func<CargoExchangeWorkbenchUpgradeDescription> cargoExchangeWorkbenchUpgradeDescriptionFunc, Func<CollectionTableUpgradeSlotDescription> collectionTableUpgradeSlotDescriptionFunc, Func<MoneyWorkbenchUpgradeDescription> moneyWorkbenchUpgradeDescriptionFunc, Func<AlarmCarUpgradeDescription> alarmCarUpgradeDescriptionFunc, Func<PoliceRadioCarUpgradeDescription> policeRadioCarUpgradeDescriptionFunc, Func<HornCarUpgradeDescription> hornCarUpgradeDescriptionFunc, Func<EcuCarUpgradeDescription> ecuCarUpgradeDescriptionFunc, Func<TurbochargerCarUpgradeDescription> turbochargerCarUpgradeDescriptionFunc, Func<EngineCoolingCarUpgradeDescription> engineCoolingCarUpgradeDescriptionFunc, Func<NitroCarUpgradeDescription> nitroCarUpgradeDescriptionFunc, Func<SuspensionCarUpgradeDescription> suspensionCarUpgradeDescriptionFunc, Func<SteeringRackCarUpgradeDescription> steeringRackCarUpgradeDescriptionFunc, Func<TrunkInventoryCarUpgradeDescription> trunkInventoryCarUpgradeDescriptionFunc, Func<TrunkCargoInventoryCarUpgradeDescription> trunkCargoInventoryCarUpgradeDescriptionFunc, Func<CumulativeItemDescription> cumulativeItemDescriptionFunc, Func<DefenseBlockDefenseModuleDescription> defenseBlockDefenseModuleDescriptionFunc, Func<DefenseBlockSpecialModuleDescription> defenseBlockSpecialModuleDescriptionFunc, Func<PlotBuildingDecoderDescription> plotBuildingDecoderDescriptionFunc, Func<FirstAidCabinetDescription> firstAidCabinetDescriptionFunc, Func<BillOfSaleDescription> billOfSaleDescriptionFunc, Func<PoliceBadgeDescription> policeBadgeDescriptionFunc, Func<CryptoWorkbenchDescription> cryptoWorkbenchDescriptionFunc, Func<VideoCardDescription> videoCardDescriptionFunc, Func<CryptoWorkbenchEfficiencyUpgradeDescription> cryptoWorkbenchEfficiencyUpgradeDescriptionFunc, Func<CryptoWorkbenchSpeedupUpgradeDescription> cryptoWorkbenchSpeedupUpgradeDescriptionFunc, Func<CargoProductionWorkbenchDescription> cargoProductionWorkbenchDescriptionFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> cargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc, Func<CargoChargeWorkbenchSpeedupUpgradeDescription> cargoChargeWorkbenchSpeedupUpgradeDescriptionFunc, Func<RouletteChipDescription> rouletteChipDescriptionFunc, Func<BoltCutterDescription> boltCutterDescriptionFunc) { }

	public AlarmCarUpgradeDescription get_AlarmCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<AlarmCarUpgradeDescription> get_AlarmCarUpgradeDescriptionFunc() { }

	public AmmoDescription get_Ammo() { }

	[CompilerGenerated]
	public Func<AmmoDescription> get_AmmoFunc() { }

	public ArmorDescription get_Armor() { }

	[CompilerGenerated]
	public Func<ArmorDescription> get_ArmorFunc() { }

	public int get_BasePrice() { }

	[CompilerGenerated]
	public Func<Int32> get_BasePriceFunc() { }

	public BillOfSaleDescription get_BillOfSaleDescription() { }

	[CompilerGenerated]
	public Func<BillOfSaleDescription> get_BillOfSaleDescriptionFunc() { }

	public BoltCutterDescription get_BoltCutterDescription() { }

	[CompilerGenerated]
	public Func<BoltCutterDescription> get_BoltCutterDescriptionFunc() { }

	public CarSlotDescription get_Car() { }

	[CompilerGenerated]
	public Func<CarSlotDescription> get_CarFunc() { }

	public CargoChargeWorkbenchDescription get_CargoChargeWorkbenchDescription() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchDescription> get_CargoChargeWorkbenchDescriptionFunc() { }

	public CargoChargeWorkbenchSpeedupUpgradeDescription get_CargoChargeWorkbenchSpeedupUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchSpeedupUpgradeDescription> get_CargoChargeWorkbenchSpeedupUpgradeDescriptionFunc() { }

	public CargoExchangeWorkbenchDescription get_CargoExchangeWorkbenchDescription() { }

	[CompilerGenerated]
	public Func<CargoExchangeWorkbenchDescription> get_CargoExchangeWorkbenchDescriptionFunc() { }

	public CargoExchangeWorkbenchUpgradeDescription get_CargoExchangeWorkbenchUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CargoExchangeWorkbenchUpgradeDescription> get_CargoExchangeWorkbenchUpgradeDescriptionFunc() { }

	public CargoOpenWorkbenchDescription get_CargoOpenWorkbenchDescription() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchDescription> get_CargoOpenWorkbenchDescriptionFunc() { }

	public CargoOpenWorkbenchUpgradeDescription get_CargoOpenWorkbenchUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchUpgradeDescription> get_CargoOpenWorkbenchUpgradeDescriptionFunc() { }

	public CargoProductionWorkbenchDescription get_CargoProductionWorkbenchDescription() { }

	[CompilerGenerated]
	public Func<CargoProductionWorkbenchDescription> get_CargoProductionWorkbenchDescriptionFunc() { }

	public CargoProductionWorkbenchResultWeightsUpgradeDescription get_CargoProductionWorkbenchResultWeightsUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> get_CargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc() { }

	public ICarUpgradeDescription get_CarUpgradeDescription() { }

	public CarUpgradesHolderTypeDescription get_CarUpgradesHolderTypeDescription() { }

	[CompilerGenerated]
	public InventoryItemCellsSize get_CellsSize() { }

	public CollectionTableDescription get_CollectionTable() { }

	[CompilerGenerated]
	public Func<CollectionTableDescription> get_CollectionTableFunc() { }

	public CollectionTableUpgradeSlotDescription get_CollectionTableUpgradeSlotDescription() { }

	[CompilerGenerated]
	public Func<CollectionTableUpgradeSlotDescription> get_CollectionTableUpgradeSlotDescriptionFunc() { }

	public CompoundWallDescription get_CompoundWallDescription() { }

	[CompilerGenerated]
	public Func<CompoundWallDescription> get_CompoundWallDescriptionFunc() { }

	public CryptoWorkbenchDescription get_CryptoWorkbenchDescription() { }

	[CompilerGenerated]
	public Func<CryptoWorkbenchDescription> get_CryptoWorkbenchDescriptionFunc() { }

	public CryptoWorkbenchEfficiencyUpgradeDescription get_CryptoWorkbenchEfficiencyUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CryptoWorkbenchEfficiencyUpgradeDescription> get_CryptoWorkbenchEfficiencyUpgradeDescriptionFunc() { }

	public CryptoWorkbenchSpeedupUpgradeDescription get_CryptoWorkbenchSpeedupUpgradeDescription() { }

	[CompilerGenerated]
	public Func<CryptoWorkbenchSpeedupUpgradeDescription> get_CryptoWorkbenchSpeedupUpgradeDescriptionFunc() { }

	public CumulativeItemDescription get_CumulativeItemDescription() { }

	[CompilerGenerated]
	public Func<CumulativeItemDescription> get_CumulativeItemDescriptionFunc() { }

	public DefenseBlockDefenseModuleDescription get_DefenseBlockDefenseModuleDescription() { }

	[CompilerGenerated]
	public Func<DefenseBlockDefenseModuleDescription> get_DefenseBlockDefenseModuleDescriptionFunc() { }

	public DefenseBlockSpecialModuleDescription get_DefenseBlockSpecialModuleDescription() { }

	[CompilerGenerated]
	public Func<DefenseBlockSpecialModuleDescription> get_DefenseBlockSpecialModuleDescriptionFunc() { }

	[CompilerGenerated]
	public int get_Durability() { }

	public EcuCarUpgradeDescription get_EcuCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<EcuCarUpgradeDescription> get_EcuCarUpgradeDescriptionFunc() { }

	public EngineCoolingCarUpgradeDescription get_EngineCoolingCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<EngineCoolingCarUpgradeDescription> get_EngineCoolingCarUpgradeDescriptionFunc() { }

	public FirstAidCabinetDescription get_FirstAidCabinetDescription() { }

	[CompilerGenerated]
	public Func<FirstAidCabinetDescription> get_FirstAidCabinetDescriptionFunc() { }

	public bool get_HasArmorOrAmmo() { }

	public bool get_HasCumulativePoints() { }

	[CompilerGenerated]
	public bool get_HasDurability() { }

	public HelicopterSlotDescription get_Helicopter() { }

	[CompilerGenerated]
	public Func<HelicopterSlotDescription> get_HelicopterFunc() { }

	public HornCarUpgradeDescription get_HornCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<HornCarUpgradeDescription> get_HornCarUpgradeDescriptionFunc() { }

	[CompilerGenerated]
	public int get_InventoryLines() { }

	public bool get_IsAmmo() { }

	[CompilerGenerated]
	public bool get_IsBackpack() { }

	[CompilerGenerated]
	public bool get_IsBelt() { }

	public bool get_IsBoltCutter() { }

	public bool get_IsCar() { }

	public bool get_IsConsumable() { }

	public bool get_IsDecoder() { }

	public bool get_IsEquip() { }

	public bool get_IsEquipNotWeapon() { }

	public bool get_IsHelicopter() { }

	[CompilerGenerated]
	public bool get_IsKey() { }

	public bool get_IsPocketItem() { }

	public bool get_IsPoliceBadge() { }

	public bool get_IsRouletteChip() { }

	[CompilerGenerated]
	public bool get_IsSellAvailable() { }

	[CompilerGenerated]
	public bool get_IsStackable() { }

	public bool get_IsThrowable() { }

	public bool get_IsUsable() { }

	public bool get_IsVest() { }

	public bool get_IsWeapon() { }

	public MainBuildingDescription get_MainBuildingDescription() { }

	[CompilerGenerated]
	public Func<MainBuildingDescription> get_MainBuildingDescriptionFunc() { }

	public MoneyWorkbenchUpgradeDescription get_MoneyWorkbenchUpgradeDescription() { }

	[CompilerGenerated]
	public Func<MoneyWorkbenchUpgradeDescription> get_MoneyWorkbenchUpgradeDescriptionFunc() { }

	public NitroCarUpgradeDescription get_NitroCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<NitroCarUpgradeDescription> get_NitroCarUpgradeDescriptionFunc() { }

	public OutbuildingDescription get_OutbuildingDescription() { }

	[CompilerGenerated]
	public Func<OutbuildingDescription> get_OutbuildingDescriptionFunc() { }

	public PlotBuildingDecoderDescription get_PlotBuildingDecoderDescription() { }

	[CompilerGenerated]
	public Func<PlotBuildingDecoderDescription> get_PlotBuildingDecoderDescriptionFunc() { }

	[CompilerGenerated]
	public int get_PocketCount() { }

	public PoliceBadgeDescription get_PoliceBadgeDescription() { }

	[CompilerGenerated]
	public Func<PoliceBadgeDescription> get_PoliceBadgeDescriptionFunc() { }

	public PoliceRadioCarUpgradeDescription get_PoliceRadioCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<PoliceRadioCarUpgradeDescription> get_PoliceRadioCarUpgradeDescriptionFunc() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	public RouletteChipDescription get_RouletteChipDescription() { }

	[CompilerGenerated]
	public Func<RouletteChipDescription> get_RouletteChipDescriptionFunc() { }

	public int get_SellPrice() { }

	[CompilerGenerated]
	public Func<Int32> get_SellPriceFunc() { }

	public InventoryItemSellPriceModifier get_SellPriceModifier() { }

	[CompilerGenerated]
	public Func<InventoryItemSellPriceModifier> get_SellPriceModifierFunc() { }

	public ShelvingDescription get_ShelvingDescription() { }

	[CompilerGenerated]
	public Func<ShelvingDescription> get_ShelvingDescriptionFunc() { }

	[CompilerGenerated]
	public int get_StackSize() { }

	public SteeringRackCarUpgradeDescription get_SteeringRackCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<SteeringRackCarUpgradeDescription> get_SteeringRackCarUpgradeDescriptionFunc() { }

	public StorageDescription get_StorageDescription() { }

	[CompilerGenerated]
	public Func<StorageDescription> get_StorageDescriptionFunc() { }

	public SuspensionCarUpgradeDescription get_SuspensionCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<SuspensionCarUpgradeDescription> get_SuspensionCarUpgradeDescriptionFunc() { }

	public ThrowableItemDescription get_ThrowableItem() { }

	[CompilerGenerated]
	public Func<ThrowableItemDescription> get_ThrowableItemFunc() { }

	public TrunkCargoInventoryCarUpgradeDescription get_TrunkCargoInventoryCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<TrunkCargoInventoryCarUpgradeDescription> get_TrunkCargoInventoryCarUpgradeDescriptionFunc() { }

	public TrunkInventoryCarUpgradeDescription get_TrunkInventoryCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<TrunkInventoryCarUpgradeDescription> get_TrunkInventoryCarUpgradeDescriptionFunc() { }

	public TurbochargerCarUpgradeDescription get_TurbochargerCarUpgradeDescription() { }

	[CompilerGenerated]
	public Func<TurbochargerCarUpgradeDescription> get_TurbochargerCarUpgradeDescriptionFunc() { }

	[CompilerGenerated]
	public InventoryItemType get_Type() { }

	public UsableItemDescription get_UsableItem() { }

	[CompilerGenerated]
	public Func<UsableItemDescription> get_UsableItemFunc() { }

	public VideoCardDescription get_VideoCardDescription() { }

	[CompilerGenerated]
	public Func<VideoCardDescription> get_VideoCardDescriptionFunc() { }

	public WeaponDescription get_Weapon() { }

	[CompilerGenerated]
	public Func<WeaponDescription> get_WeaponFunc() { }

}

