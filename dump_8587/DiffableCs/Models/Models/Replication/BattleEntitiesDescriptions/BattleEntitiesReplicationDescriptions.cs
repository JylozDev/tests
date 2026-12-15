namespace Models.Replication.BattleEntitiesDescriptions;

public class BattleEntitiesReplicationDescriptions : IBattleEntitiesReplicationDescriptions
{
	private readonly Enum<BattleEntityReplicationDescription> _enum; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Character>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Container>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <ContainerInventory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Loot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LootInventory>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Door>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LocationKinematicObjectsController>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotKinematicObjectsController>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Car>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Helicopter>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <BreakableCollidersSet>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Building>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <MetalDetector>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <CarTrunk>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <HelicopterTrunk>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Cargo>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <VehicleLoot>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <VehicleLootInventory>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <StorageInventory>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotContainerInventory>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Plot>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <CargoOpenWorkbenchSlotInventory>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Grenade>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <CargoExchanger>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <SettlementCash>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotCarTrunk>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotHelicopterTrunk>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <FurnitureLoot>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <FurnitureLootInventory>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <BuilderLootInventory>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LocationEventCargo>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <CashLootNode>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LocationReplicationGroup>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotBuildingDefenseBlock>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <HoldingCell>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Buyer>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <BuyerInventory>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <CopRewardBox>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotBuildingCryptoWorkbench>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <Roulette>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LocationDefenseBlock>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <LocationDefenseBlockPrivate>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PlotLoot>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PersonalRepository>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly BattleEntityReplicationDescription <PoliceBadgeRepository>k__BackingField; //Field offset: 0x178

	public override BattleEntityReplicationDescription BreakableCollidersSet
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription BuilderLootInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Building
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription Buyer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription BuyerInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Car
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription CargoExchanger
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription CargoOpenWorkbenchSlotInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription CarTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription CashLootNode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Character
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription ContainerInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription CopRewardBox
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Door
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ReadOnlyEnum<BattleEntityReplicationDescription> Enum
	{
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription FurnitureLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription FurnitureLootInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Grenade
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription HelicopterTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription HoldingCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription LocationDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription LocationDefenseBlockPrivate
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription LocationEventCargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription LocationKinematicObjectsController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription LocationReplicationGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Loot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription LootInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription MetalDetector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription PersonalRepository
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Plot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotBuildingCryptoWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotBuildingDefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotCarTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotContainerInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotHelicopterTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PlotKinematicObjectsController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BattleEntityReplicationDescription PlotLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription PoliceBadgeRepository
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription Roulette
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription SettlementCash
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription StorageInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription VehicleLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override BattleEntityReplicationDescription VehicleLootInventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleEntitiesReplicationDescriptions(BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationDescription location) { }

	private BattleEntityReplicationDescription Add(bool condition, string id, int maxCount) { }

	private BattleEntityReplicationDescription Add(string id, int maxCount) { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_BreakableCollidersSet() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_BuilderLootInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Building() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Buyer() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_BuyerInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Car() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Cargo() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_CargoExchanger() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_CargoOpenWorkbenchSlotInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_CarTrunk() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_CashLootNode() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Character() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Container() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_ContainerInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_CopRewardBox() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Door() { }

	public override ReadOnlyEnum<BattleEntityReplicationDescription> get_Enum() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_FurnitureLoot() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_FurnitureLootInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Grenade() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Helicopter() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_HelicopterTrunk() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_HoldingCell() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LocationDefenseBlock() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LocationDefenseBlockPrivate() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LocationEventCargo() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LocationKinematicObjectsController() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LocationReplicationGroup() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Loot() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_LootInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_MetalDetector() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PersonalRepository() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Plot() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotBuildingCryptoWorkbench() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotBuildingDefenseBlock() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotCarTrunk() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotContainerInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotHelicopterTrunk() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotKinematicObjectsController() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PlotLoot() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_PoliceBadgeRepository() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_Roulette() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_SettlementCash() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_StorageInventory() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_VehicleLoot() { }

	[CompilerGenerated]
	public override BattleEntityReplicationDescription get_VehicleLootInventory() { }

}

