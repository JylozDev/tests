namespace Game.Battle.Inventory;

public class ItemSendMessageUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public CarBenchItemMoveContext from; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <TryShowAttentionForUnsetCarBench>g__OnApplyClick|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IMessage message; //Field offset: 0x18
		public IItemMoveContext from; //Field offset: 0x20
		public IItemMoveContext to; //Field offset: 0x28

		public <>c__DisplayClass22_0() { }

		internal void <CheckShowAttentionRemoveVehicle>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IMessage message; //Field offset: 0x18
		public IItemMoveContext from; //Field offset: 0x20
		public IItemMoveContext to; //Field offset: 0x28

		public <>c__DisplayClass23_0() { }

		internal void <CheckShowAttentionReuseVehicle>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IMessage message; //Field offset: 0x18
		public IItemMoveContext from; //Field offset: 0x20
		public IItemMoveContext to; //Field offset: 0x28

		public <>c__DisplayClass24_0() { }

		internal void <CheckShowAttentionReplaceVehicle>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IMessage message; //Field offset: 0x18
		public IItemMoveContext from; //Field offset: 0x20
		public IItemMoveContext to; //Field offset: 0x28

		public <>c__DisplayClass25_0() { }

		internal void <CheckShowAttentionReuseAndReplaceVehicle>b__0() { }

		internal void <CheckShowAttentionReuseAndReplaceVehicle>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public BuilderItemMoveContext from; //Field offset: 0x18

		public <>c__DisplayClass55_0() { }

		internal void <UnsetBuilder>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public InventoryItemMoveContext from; //Field offset: 0x18
		public BuilderItemMoveContext to; //Field offset: 0x20
		public FromInventoryToBuilderMessage message; //Field offset: 0x28

		public <>c__DisplayClass56_0() { }

		internal void <InventoryToBuilder>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public BuilderItemMoveContext from; //Field offset: 0x18
		public InventoryItemMoveContext to; //Field offset: 0x20
		public IMessage message; //Field offset: 0x28

		public <>c__DisplayClass57_0() { }

		internal void <BuilderToInventory>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x10
		public IInventorySlotModel replacedInventoryItemSlot; //Field offset: 0x18
		public InventoryItemMoveContext inventoryMoveContext; //Field offset: 0x20
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28

		public <>c__DisplayClass66_0() { }

		internal void <SwapBuilderWithInventory>b__0() { }

	}

	[CompilerGenerated]
	private struct <BuilderToBuilder>d__58 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BuilderItemMoveContext from; //Field offset: 0x28
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x30
		public BuilderItemMoveContext to; //Field offset: 0x38
		public int count; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <IsBlockedByBuildingLoot>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x10
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x18
		private IBuildingBuilderSlotModel <buildingSlotModel>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <NeedShowModalOnBuilderSwap>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Boolean>> <>t__builder; //Field offset: 0x8
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x10
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x18
		public InventoryItemMoveContext inventoryMoveContext; //Field offset: 0x20
		public IInventorySlotModel replacedInventoryItemSlot; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendCheckLootInsideBuilder>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Boolean>> <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x18
		private BlockedSlotsModel <blockedSlotsModel>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendCheckSpawnLootOnBuilderSwap>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Boolean>> <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x18
		public InventoryItemMoveContext inventoryMoveContext; //Field offset: 0x20
		public IInventorySlotModel replacedInventoryItemSlot; //Field offset: 0x28
		private BlockedSlotsModel <blockedSlotsModel>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<IValue, IValue>> <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IItemMoveContext slot; //Field offset: 0x18
		public IMessage message; //Field offset: 0x20
		private BlockedSlotsModel <blockedSlotsModel>5__2; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<IValue, IValue>> <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x10
		public IItemMoveContext slot1; //Field offset: 0x18
		public IItemMoveContext slot2; //Field offset: 0x20
		public IMessage message; //Field offset: 0x28
		private BlockedSlotsModel <blockedSlotsModel>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMessage>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28
		public IReadOnlyList<IItemMoveContext> slots; //Field offset: 0x30
		public IMessage message; //Field offset: 0x38
		private BlockedSlotsModel <blockedSlotsModel>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendWithBuildingLootCheck>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x30
		public IBuildingBuilderSlotModel buildingSlotModel; //Field offset: 0x38
		public Action sendMessage; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SwapBuilderWithInventory>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BuilderItemMoveContext builderMoveContext; //Field offset: 0x28
		public IInventorySlotModel replacedInventoryItemSlot; //Field offset: 0x30
		public InventoryItemMoveContext inventoryMoveContext; //Field offset: 0x38
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x40
		private <>c__DisplayClass66_0 <>8__1; //Field offset: 0x48
		private object <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TraderToEquip>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28
		public TraderItemMoveContext from; //Field offset: 0x30
		public EquipItemMoveContext to; //Field offset: 0x38
		public int count; //Field offset: 0x40
		public int totalPrice; //Field offset: 0x44
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TraderToInventory>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28
		public TraderItemMoveContext from; //Field offset: 0x30
		public InventoryItemMoveContext to; //Field offset: 0x38
		public int count; //Field offset: 0x40
		public int totalPrice; //Field offset: 0x44
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TraderToPocket>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x28
		public TraderItemMoveContext from; //Field offset: 0x30
		public PocketItemMoveContext to; //Field offset: 0x38
		public int count; //Field offset: 0x40
		public int totalPrice; //Field offset: 0x44
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnsetInventoryItem>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public InventoryItemMoveContext from; //Field offset: 0x28
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x30
		private bool <isCash>5__2; //Field offset: 0x38
		private int <amount>5__3; //Field offset: 0x3C
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UseConsumableItem>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public IInventoryItemMoveContext from; //Field offset: 0x28
		public ItemSendMessageUpdater <>4__this; //Field offset: 0x30
		public int inventoryEntityId; //Field offset: 0x38
		private InventoryItemDescription <item>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly ItemMoveModel _model; //Field offset: 0x30
	private readonly IRoomConnection _roomConnection; //Field offset: 0x38
	private readonly InputActions _inputActions; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x50
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60

	public ItemSendMessageUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions) { }

	[AsyncStateMachine(typeof(<BuilderToBuilder>d__58))]
	private void BuilderToBuilder(BuilderItemMoveContext from, BuilderItemMoveContext to, int count) { }

	private void BuilderToInventory(BuilderItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void CarBenchToCarBench(CarBenchItemMoveContext from, CarBenchItemMoveContext to) { }

	private void CarBenchToInventory(CarBenchItemMoveContext from, InventoryItemMoveContext to) { }

	private void CarUpgradesToInventory(CarUpgradeMoveContext from, InventoryItemMoveContext to) { }

	private void CarUpgradeToCarUpgrade(CarUpgradeMoveContext from, CarUpgradeMoveContext to, int count) { }

	private void CheckShowAttentionRemoveVehicle(IPlotVehicleModel plotVehicleModel, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId) { }

	private void CheckShowAttentionReplaceVehicle(IPlotVehicleModel plotVehicleModel, CarSlotDescription newCar, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId) { }

	private void CheckShowAttentionReuseAndReplaceVehicle(IPlotVehicleModel fromPlotVehicleModel, IPlotVehicleModel toPlotVehicleModel, CarSlotDescription fromCar, CarSlotDescription toCar, IMessage message, IItemMoveContext from, IItemMoveContext to, int fromEntityId, int toEntityId) { }

	private void CheckShowAttentionReuseVehicle(IPlotVehicleModel plotVehicleModel, IMessage message, IItemMoveContext from, IItemMoveContext to, int benchEntityId) { }

	private IEither<Unit, Boolean> ClientSideCheck(bool result) { }

	private void CopSalaryToEquip(CopSalaryItemMoveContext from, EquipItemMoveContext to, int count) { }

	private void CopSalaryToInventory(CopSalaryItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void CopSalaryToPocket(CopSalaryItemMoveContext from, PocketItemMoveContext to, int count) { }

	private void DefenseBlockModuleToDefenseBlockModule(DefenseBlockModuleItemMoveContext from, DefenseBlockModuleItemMoveContext to) { }

	private void DefenseBlockModuleToInventoryItem(DefenseBlockModuleItemMoveContext from, InventoryItemMoveContext to) { }

	private void EquipToCollection(EquipItemMoveContext from, CollectionItemMoveContext to) { }

	private void EquipToEquip(EquipItemMoveContext from, EquipItemMoveContext to, int count) { }

	private void EquipToExternal(EquipItemMoveContext from, ExternalItemMoveContext to, int count) { }

	private void EquipToInventory(EquipItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void ExternalToEquip(ExternalItemMoveContext from, EquipItemMoveContext to, int count) { }

	private void ExternalToExternal(ExternalItemMoveContext from, ExternalItemMoveContext to, int count) { }

	private void ExternalToInventory(ExternalItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void ExternalToPocket(ExternalItemMoveContext from, PocketItemMoveContext to, int count) { }

	private void HelicopterBenchToHelicopterBench(HelicopterBenchItemMoveContext from, HelicopterBenchItemMoveContext to) { }

	private void HelicopterBenchToInventory(HelicopterBenchItemMoveContext from, InventoryItemMoveContext to) { }

	private void InventoryItemToDefenseBlockModule(InventoryItemMoveContext from, DefenseBlockModuleItemMoveContext to) { }

	private void InventoryItemToSpecialModule(InventoryItemMoveContext from, SpecialModuleItemMoveContext to) { }

	private void InventoryToBuilder(InventoryItemMoveContext from, BuilderItemMoveContext to, int count) { }

	private void InventoryToCarBench(InventoryItemMoveContext from, CarBenchItemMoveContext to) { }

	private void InventoryToCarUpgrades(InventoryItemMoveContext from, CarUpgradeMoveContext to) { }

	private void InventoryToCollection(InventoryItemMoveContext from, CollectionItemMoveContext to) { }

	private void InventoryToEquip(InventoryItemMoveContext from, EquipItemMoveContext to, int count) { }

	private void InventoryToExternal(InventoryItemMoveContext from, ExternalItemMoveContext to, int count) { }

	private void InventoryToHelicopterBench(InventoryItemMoveContext from, HelicopterBenchItemMoveContext to) { }

	private void InventoryToInventory(InventoryItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void InventoryToLaunderingMoneyWorkbench(InventoryItemMoveContext from, int entityTo) { }

	private void InventoryToPocket(InventoryItemMoveContext from, PocketItemMoveContext to, int count) { }

	[AsyncStateMachine(typeof(<IsBlockedByBuildingLoot>d__63))]
	private IAwaiter<Boolean> IsBlockedByBuildingLoot(BuilderItemMoveContext builderMoveContext) { }

	[AsyncStateMachine(typeof(<NeedShowModalOnBuilderSwap>d__67))]
	private IAwaiter<IEither`2<Unit, Boolean>> NeedShowModalOnBuilderSwap(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot) { }

	private void OnTraderBuyResult(IEither<IValue, IValue> result, TraderItemMoveContext from, int totalPrice) { }

	private void PlayDropSound(IItemMoveContext from) { }

	private void PocketToCollection(PocketItemMoveContext from, CollectionItemMoveContext to) { }

	private void PocketToExternal(PocketItemMoveContext from, ExternalItemMoveContext to, int count) { }

	private void PocketToInventory(PocketItemMoveContext from, InventoryItemMoveContext to, int count) { }

	private void PocketToPocket(PocketItemMoveContext from, PocketItemMoveContext to, int count) { }

	private void RouletteInventoryToInventory(ChipsItemMoveContext from, InventoryItemMoveContext to, int count) { }

	[AsyncStateMachine(typeof(<SendCheckLootInsideBuilder>d__65))]
	private IAwaiter<IEither`2<Unit, Boolean>> SendCheckLootInsideBuilder(BuilderItemMoveContext builderMoveContext) { }

	[AsyncStateMachine(typeof(<SendCheckSpawnLootOnBuilderSwap>d__68))]
	private IAwaiter<IEither`2<Unit, Boolean>> SendCheckSpawnLootOnBuilderSwap(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot) { }

	[AsyncStateMachine(typeof(<SendMessage>d__77))]
	private IAwaiter<IEither`2<IValue, IValue>> SendMessage(IMessage message, IItemMoveContext slot) { }

	[AsyncStateMachine(typeof(<SendMessage>d__79))]
	private void SendMessage(IMessage message, IReadOnlyList<IItemMoveContext> slots) { }

	[AsyncStateMachine(typeof(<SendMessage>d__78))]
	private IAwaiter<IEither`2<IValue, IValue>> SendMessage(IMessage message, IItemMoveContext slot1, IItemMoveContext slot2) { }

	[AsyncStateMachine(typeof(<SendWithBuildingLootCheck>d__61))]
	private void SendWithBuildingLootCheck(BuilderItemMoveContext builderMoveContext, IBuildingBuilderSlotModel buildingSlotModel, Action sendMessage) { }

	private void SendWithMoveBuilderSlotModalDialog(BuilderItemMoveContext builderMoveContext, Action sendMessage) { }

	private void SpecialModuleToInventoryItem(SpecialModuleItemMoveContext from, InventoryItemMoveContext to) { }

	private void SpecialModuleToSpecialModule(SpecialModuleItemMoveContext from, SpecialModuleItemMoveContext to) { }

	[AsyncStateMachine(typeof(<SwapBuilderWithInventory>d__66))]
	private void SwapBuilderWithInventory(BuilderItemMoveContext builderMoveContext, InventoryItemMoveContext inventoryMoveContext, IInventorySlotModel replacedInventoryItemSlot) { }

	[AsyncStateMachine(typeof(<TraderToEquip>d__31))]
	private void TraderToEquip(TraderItemMoveContext from, EquipItemMoveContext to, int count, int totalPrice) { }

	[AsyncStateMachine(typeof(<TraderToInventory>d__30))]
	private void TraderToInventory(TraderItemMoveContext from, InventoryItemMoveContext to, int count, int totalPrice) { }

	[AsyncStateMachine(typeof(<TraderToPocket>d__32))]
	private void TraderToPocket(TraderItemMoveContext from, PocketItemMoveContext to, int count, int totalPrice) { }

	private bool TryShowAttentionForUnsetCarBench(CarBenchItemMoveContext from) { }

	private bool TryShowBlockedByBuildingLootNotification(IBuildingBuilderSlotModel buildingSlotModel) { }

	private bool TryShowMoveBuilderSlotModalDialog(BuilderSlotModel slotModel, Action confirmAction) { }

	private bool TryShowPlotVehicleRequestExceededLimitNotification() { }

	private void UnsetBuilder(BuilderItemMoveContext from) { }

	[AsyncStateMachine(typeof(<UnsetInventoryItem>d__33))]
	private void UnsetInventoryItem(InventoryItemMoveContext from) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<UseConsumableItem>d__14))]
	private void UseConsumableItem(IInventoryItemMoveContext from, int inventoryEntityId) { }

}

