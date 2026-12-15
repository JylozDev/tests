namespace Game.Battle;

public class TargetPriorityViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Header("Unavailable Priority")]
	[SerializeField]
	private TargetActionPriority <UnavailableAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Header("BattleCharacter")]
	[SerializeField]
	private TargetActionPriority <BattleCharacterContextInteraction>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <BattleCharacterArrestAction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <BattleCharacterRevive>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <BattleCharacterAcceptBribe>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <BattleCharacterForceArrest>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Header("Vehicles")]
	[SerializeField]
	private TargetActionPriority <VehicleAction>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <VehicleSpawner>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[Header("RefillAmmo")]
	[SerializeField]
	private TargetActionPriority <RefillAmmo>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Cash Withdrawal")]
	[SerializeField]
	private TargetActionPriority <CashWithdrawal>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[Header("Bank Manager")]
	[SerializeField]
	private TargetActionPriority <BankManager>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Container")]
	[SerializeField]
	private TargetActionPriority <ContainerHigh>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[Header("Door")]
	[SerializeField]
	private TargetActionPriority <DoorAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <CloseDoorAction>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[Header("HideObject")]
	[SerializeField]
	private TargetActionPriority <HideObjectAction>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Header("Loot")]
	[SerializeField]
	private TargetActionPriority <LootAction>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[Header("LootNode")]
	[SerializeField]
	private TargetActionPriority <LootNodeAction>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Cumulative Charger")]
	[SerializeField]
	private TargetActionPriority <CumulativeChargeAction>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[Header("LootObject")]
	[SerializeField]
	private TargetActionPriority <LootObjectTake>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Npc")]
	[SerializeField]
	private TargetActionPriority <NpcAction>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[Header("SecurityPanel")]
	[SerializeField]
	private TargetActionPriority <SecurityPanelAction>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Header("Breakable collider")]
	[SerializeField]
	private TargetActionPriority <BreakColliderAction>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[Header("Cargo")]
	[SerializeField]
	private TargetActionPriority <CargoAction>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Header("Bank Safe")]
	[SerializeField]
	private TargetActionPriority <DrillAction>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <CloseSafeAction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Collection Table")]
	[SerializeField]
	private TargetActionPriority <OpenCollectionTable>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[Header("Workbench")]
	[SerializeField]
	private TargetActionPriority <InteractWorkbenchAction>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <InteractShelvingAction>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private TargetActionPriority <InteractMoneyWorkbenchAction>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("VehicleLoot")]
	[SerializeField]
	private TargetActionPriority <VehicleLoot>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[Header("StorageBox")]
	[SerializeField]
	private TargetActionPriority <StorageBoxOpen>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Header("PlotContainer")]
	[SerializeField]
	private TargetActionPriority <PlotContainerOpen>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[Header("Switch")]
	[SerializeField]
	private TargetActionPriority <TriggerSwitch>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Header("CargoSell")]
	[SerializeField]
	private TargetActionPriority <TriggerCargoSell>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	[Header("CargoExchange")]
	[SerializeField]
	private TargetActionPriority <CargoExchange>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Header("ClanBattleConquest")]
	[SerializeField]
	private TargetActionPriority <ClanBattleConquestOpen>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[Header("CopJob")]
	[SerializeField]
	private TargetActionPriority <CopJob>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Laptop")]
	[SerializeField]
	private TargetActionPriority <LaptopAction>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[Header("Customization")]
	[SerializeField]
	private TargetActionPriority <Customization>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Header("PlanningBoard")]
	[SerializeField]
	private TargetActionPriority <PlanningBoard>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	[Header("Mailbox")]
	[SerializeField]
	private TargetActionPriority <Mailbox>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[Header("GunsmithBench")]
	[SerializeField]
	private TargetActionPriority <GunsmithBench>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	[Header("CarBench")]
	[SerializeField]
	private TargetActionPriority <CarBench>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("HelicopterBench")]
	[SerializeField]
	private TargetActionPriority <HelicopterBench>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	[Header("VehicleSkinsBench")]
	[SerializeField]
	private TargetActionPriority <VehicleSkinsBench>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[Header("TaxPoint")]
	[SerializeField]
	private TargetActionPriority <CollectTaxes>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	[Header("Builder")]
	[SerializeField]
	private TargetActionPriority <Builder>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[Header("Ordinary Objects")]
	[SerializeField]
	private TargetActionPriority <OrdinaryObject>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	[Header("Tutorial")]
	[SerializeField]
	private TargetActionPriority <Tutorial>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[Header("Roulette")]
	[SerializeField]
	private TargetActionPriority <Roulette>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	[Header("Defense Block")]
	[SerializeField]
	private TargetActionPriority <DefenseBlock>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Header("Access")]
	[SerializeField]
	private TargetActionPriority <Access>k__BackingField; //Field offset: 0xE4
	[CompilerGenerated]
	[Header("Point Of Interest")]
	[SerializeField]
	private TargetActionPriority <PointOfInterest>k__BackingField; //Field offset: 0xE8

	public private TargetActionPriority Access
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority BankManager
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BattleCharacterAcceptBribe
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BattleCharacterArrestAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BattleCharacterContextInteraction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BattleCharacterForceArrest
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BattleCharacterRevive
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority BreakColliderAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority Builder
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority CarBench
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority CargoAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority CargoExchange
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority CashWithdrawal
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority ClanBattleConquestOpen
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority CloseDoorAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority CloseSafeAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority CollectTaxes
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority ContainerHigh
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority CopJob
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority CumulativeChargeAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority Customization
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority DoorAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority DrillAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority GunsmithBench
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority HelicopterBench
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority HideObjectAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority InteractMoneyWorkbenchAction
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority InteractShelvingAction
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority InteractWorkbenchAction
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority LaptopAction
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority LootAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority LootNodeAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority LootObjectTake
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority Mailbox
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority NpcAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority OpenCollectionTable
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority OrdinaryObject
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority PlanningBoard
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority PlotContainerOpen
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority PointOfInterest
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority RefillAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority Roulette
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority SecurityPanelAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority StorageBoxOpen
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority TriggerCargoSell
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority TriggerSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority Tutorial
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority UnavailableAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority VehicleAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetActionPriority VehicleLoot
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority VehicleSkinsBench
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private TargetActionPriority VehicleSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TargetPriorityViewDescription() { }

	[CompilerGenerated]
	public TargetActionPriority get_Access() { }

	[CompilerGenerated]
	public TargetActionPriority get_BankManager() { }

	[CompilerGenerated]
	public TargetActionPriority get_BattleCharacterAcceptBribe() { }

	[CompilerGenerated]
	public TargetActionPriority get_BattleCharacterArrestAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_BattleCharacterContextInteraction() { }

	[CompilerGenerated]
	public TargetActionPriority get_BattleCharacterForceArrest() { }

	[CompilerGenerated]
	public TargetActionPriority get_BattleCharacterRevive() { }

	[CompilerGenerated]
	public TargetActionPriority get_BreakColliderAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_Builder() { }

	[CompilerGenerated]
	public TargetActionPriority get_CarBench() { }

	[CompilerGenerated]
	public TargetActionPriority get_CargoAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_CargoExchange() { }

	[CompilerGenerated]
	public TargetActionPriority get_CashWithdrawal() { }

	[CompilerGenerated]
	public TargetActionPriority get_ClanBattleConquestOpen() { }

	[CompilerGenerated]
	public TargetActionPriority get_CloseDoorAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_CloseSafeAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_CollectTaxes() { }

	[CompilerGenerated]
	public TargetActionPriority get_ContainerHigh() { }

	[CompilerGenerated]
	public TargetActionPriority get_CopJob() { }

	[CompilerGenerated]
	public TargetActionPriority get_CumulativeChargeAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_Customization() { }

	[CompilerGenerated]
	public TargetActionPriority get_DefenseBlock() { }

	[CompilerGenerated]
	public TargetActionPriority get_DoorAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_DrillAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_GunsmithBench() { }

	[CompilerGenerated]
	public TargetActionPriority get_HelicopterBench() { }

	[CompilerGenerated]
	public TargetActionPriority get_HideObjectAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_InteractMoneyWorkbenchAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_InteractShelvingAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_InteractWorkbenchAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_LaptopAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_LootAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_LootNodeAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_LootObjectTake() { }

	[CompilerGenerated]
	public TargetActionPriority get_Mailbox() { }

	[CompilerGenerated]
	public TargetActionPriority get_NpcAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_OpenCollectionTable() { }

	[CompilerGenerated]
	public TargetActionPriority get_OrdinaryObject() { }

	[CompilerGenerated]
	public TargetActionPriority get_PlanningBoard() { }

	[CompilerGenerated]
	public TargetActionPriority get_PlotContainerOpen() { }

	[CompilerGenerated]
	public TargetActionPriority get_PointOfInterest() { }

	[CompilerGenerated]
	public TargetActionPriority get_RefillAmmo() { }

	[CompilerGenerated]
	public TargetActionPriority get_Roulette() { }

	[CompilerGenerated]
	public TargetActionPriority get_SecurityPanelAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_StorageBoxOpen() { }

	[CompilerGenerated]
	public TargetActionPriority get_TriggerCargoSell() { }

	[CompilerGenerated]
	public TargetActionPriority get_TriggerSwitch() { }

	[CompilerGenerated]
	public TargetActionPriority get_Tutorial() { }

	[CompilerGenerated]
	public TargetActionPriority get_UnavailableAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_VehicleAction() { }

	[CompilerGenerated]
	public TargetActionPriority get_VehicleLoot() { }

	[CompilerGenerated]
	public TargetActionPriority get_VehicleSkinsBench() { }

	[CompilerGenerated]
	public TargetActionPriority get_VehicleSpawner() { }

	[CompilerGenerated]
	private void set_Access(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BankManager(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BattleCharacterAcceptBribe(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BattleCharacterArrestAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BattleCharacterContextInteraction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BattleCharacterForceArrest(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BattleCharacterRevive(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_BreakColliderAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_Builder(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CarBench(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CargoAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CargoExchange(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CashWithdrawal(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_ClanBattleConquestOpen(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CloseDoorAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CloseSafeAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CollectTaxes(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_ContainerHigh(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CopJob(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_CumulativeChargeAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_Customization(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_DefenseBlock(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_DoorAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_DrillAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_GunsmithBench(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_HelicopterBench(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_HideObjectAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_InteractMoneyWorkbenchAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_InteractShelvingAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_InteractWorkbenchAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_LaptopAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_LootAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_LootNodeAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_LootObjectTake(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_Mailbox(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_NpcAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_OpenCollectionTable(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_OrdinaryObject(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_PlanningBoard(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_PlotContainerOpen(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_PointOfInterest(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_RefillAmmo(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_Roulette(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_SecurityPanelAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_StorageBoxOpen(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_TriggerCargoSell(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_TriggerSwitch(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_Tutorial(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_UnavailableAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_VehicleAction(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_VehicleLoot(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_VehicleSkinsBench(TargetActionPriority value) { }

	[CompilerGenerated]
	private void set_VehicleSpawner(TargetActionPriority value) { }

}

