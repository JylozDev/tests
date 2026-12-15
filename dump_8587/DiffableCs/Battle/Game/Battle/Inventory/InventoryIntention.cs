namespace Game.Battle.Inventory;

public class InventoryIntention
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		public ItemMoveModel itemMoveModel; //Field offset: 0x10
		public TraderItemMoveContext from; //Field offset: 0x18
		public IItemMoveContext toContext; //Field offset: 0x20
		public ShopSplitModel shopSplitModel; //Field offset: 0x28
		public int coinPricePerItem; //Field offset: 0x30

		public <>c__DisplayClass87_0() { }

		internal void <TryTraderBuy>b__0() { }

	}

	private readonly CachedItemActionModel _cachedItemActionModel; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly LootItemSoundModel _lootItemSoundModel; //Field offset: 0x20
	private readonly long _playerPublicId; //Field offset: 0x28
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x30
	private readonly IEquipSlotsModel _equipSlots; //Field offset: 0x38
	private readonly IEquipAmmoModel _equipAmmo; //Field offset: 0x40
	private readonly IPocketsModel _pocketsModel; //Field offset: 0x48
	private readonly IInventoryModel _inventory; //Field offset: 0x50
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x58
	private readonly DirtyCashModel _laptopDirtyCashModel; //Field offset: 0x60
	private readonly List<InventoryTakeCommand> _commands; //Field offset: 0x68
	private readonly List<Int32> _commandsEntityIds; //Field offset: 0x70
	private readonly DummyInventoryModel _dummyInventory; //Field offset: 0x78
	private readonly DummyEquipSlotsModel _dummyEquipSlots; //Field offset: 0x80
	private readonly DummyPocketsModel _dummyPockets; //Field offset: 0x88
	private readonly ItemActionsController _itemActionsController; //Field offset: 0x90
	private readonly PickupLootResult _pickupLootResult; //Field offset: 0x98
	private readonly INow _now; //Field offset: 0xA0
	private readonly LocationDescription _locationDescription; //Field offset: 0xA8
	private readonly BattleModeDescription _battleModeDescription; //Field offset: 0xB0
	private readonly EquipItemMoveContext[] _equipContexts; //Field offset: 0xB8
	private readonly PocketItemMoveContext[] _pocketsContexts; //Field offset: 0xC0
	private readonly IInventoryItemMoveContext[] _inventoryContexts; //Field offset: 0xC8
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0xD0
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0xD8
	private readonly RealmVersion _realmVersion; //Field offset: 0xE0
	private readonly CarUpgradeAdapters _carUpgradeAdapters; //Field offset: 0xE8
	private readonly IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockDefenseModuleDescription> _plotBuildingDefenseModuleAdapter; //Field offset: 0xF0
	private readonly IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockSpecialModuleDescription> _plotBuildingSpecialModuleAdapter; //Field offset: 0xF8

	public CachedItemActionModel CachedItemActionModel
	{
		 get { } //Length: 5
	}

	public RealmVersion RealmVersion
	{
		 get { } //Length: 7
	}

	public InventoryIntention(INow now, CachedItemActionModel cachedItemActionModel, BattleCharacterModel playerServerModel, LootItemSoundModel lootItemSoundModel, long playerPublicId, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, EquipItemMoveContext[] equipContexts, PocketItemMoveContext[] pocketsContexts, InventoryItemMoveContext[] inventoryContexts, WorldEntitiesModel worldEntitiesModel, DirtyCashModel laptopDirtyCashModel, GlobalModel globalModel) { }

	private void ApplyTakeCommand(InventoryTakeCommand command, ExternalItemMoveContext context) { }

	private void ApplyTakeCommands(int startIndex, ExternalItemMoveContext fromContext) { }

	public bool CanEquipOrUnequip(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count) { }

	private bool CanFastMoveFromRewardBox(IItemMoveContext from, out IItemAction itemAction, out Type errorType) { }

	private bool CanFastMoveInBuilder(IItemMoveContext from, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out IItemAction itemAction, out Type errorType) { }

	private bool CanFastMoveInCarBuilder(IItemMoveContext from, CarBenchSlotsModel carBenchSlotsModel, out IItemAction itemAction, out Type errorType) { }

	private bool CanFastMoveInCarUpgrades(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradesHolderTypeDescription holderType, out IItemAction itemAction, out Type errorType) { }

	private bool CanFastMoveInDefenseBlock(IItemMoveContext from, BuilderSlotsModel builderSlots, out IItemAction itemAction, out Type errorType) { }

	private bool CanFastMoveInHelicopterBuilder(IItemMoveContext from, HelicopterBenchSlotsModel helicopterBenchSlotsModel, out IItemAction itemAction, out Type errorType) { }

	private bool CanFillStack(InventoryItemDescription from, InventoryItemDescription to, int stackCount) { }

	private bool CanMoveFromCarUpgradeToInventory(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext fromContext, IItemMoveContext toContext) { }

	private bool CanMoveFromCarUpgradeToInventory(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext from, IItemMoveContext to) { }

	private bool CanMoveFromDefenseBlockToInventory(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter) { }

	private bool CanMoveFromInventoryToCarUpgrade(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, IItemMoveContext from, CarUpgradeMoveContext to) { }

	private bool CanMoveFromInventoryToCarUpgrade(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, IItemMoveContext fromContext, CarUpgradeMoveContext toContext) { }

	public bool CanMoveInCollect(IItemMoveContext from, CollectionInventoryModel inventory, EnumValue<CollectionTableSlotDescription> collectionTableSlot, out IItemAction itemInput) { }

	private bool CanMoveInIInventory(IItemMoveContext from, IInventory currentInventoryModel, out IItemAction itemInput, out Type errorType) { }

	private bool CanMoveInLaunderingMoneyWorkbench(IItemMoveContext from, int entityId, out IItemAction itemAction, out Type errorType) { }

	private bool CanMoveInPlotLoot(IItemMoveContext from, IInventoryModel inventoryModel, int entityId, out IItemAction itemInput, out Type errorType) { }

	private bool CanMoveInRoulette(ChipsItemMoveContext from, out IItemAction itemInput, out Type errorType) { }

	public bool CanMoveItem(IItemMoveContext context, CurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, IBattleEntitiesModel battleEntitiesModel) { }

	private bool CanMoveItemToEmptyCarUpgradeSlot(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, out IItemAction itemAction) { }

	private bool CanMoveItemToEmptyInventorySlot(IItemMoveContext from, out IItemAction itemAction) { }

	public ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> CanMoveOrSwap(IItemMoveContext fromContext, IItemMoveContext toContext, int count) { }

	private ValueTuple<Boolean, Boolean> CanMoveOrSwapFromInventoryToDefenseBlock(IInventoryItemMoveContext from, DefenseBlockItemMoveContext<T> to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter, out Type errorType) { }

	private ValueTuple<Boolean, Boolean, IInventoryItemMoveContext, Int32, IInventoryItemMoveContext> CanMoveToIInventory(IItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count, IInventorySlotModel ignoreSlot, Func<IItemActionModel, IItemActionModel, Int32, Boolean> checkMove) { }

	private bool CanMoveToNotEmptySlot(InventoryItemDescription item, IItemMoveContext toContext, int count, out int canMoveCount) { }

	private bool CanMoveToSlot(IItemMoveContext fromContext, IItemMoveContext toContext, int count, out int canMoveCount) { }

	private bool CanMoveUsableOrEquipItem(IItemMoveContext from, IInventoryItemModel fromModel, out IItemAction itemAction) { }

	public bool CanPickUp(LootObjectItemDescription lootObject, out Type errorType) { }

	public bool CanPickUp(InventoryItemDescription inventoryItemDescription, int count, out Type errorType) { }

	public bool CanSplit(IItemMoveContext fromContext, int count, IItemMoveContext toContext) { }

	private bool CanSwapCarUpgradeWithInventory(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext fromContext, IInventoryItemMoveContext toContext, out IInventorySlotModel firstToInventorySlot, out IInventorySlotModel fromInventorySlot) { }

	private bool CanSwapCarUpgradeWithInventoryItem(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, CarUpgradeMoveContext from, IInventoryItemMoveContext to, out IInventorySlotModel firstTo, out IInventorySlotModel fromSlot) { }

	private bool CanSwapDefenseBlockWithInventoryItem(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter, out IInventorySlotModel firstTo, out IInventorySlotModel secondFrom, out Type errorType) { }

	private bool CanSwapInventoryItemWithCarUpgrade(CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription, IInventoryItemMoveContext from, CarUpgradeMoveContext to, out IInventorySlotModel toSlot) { }

	private bool CanSwapInventoryWithCarUpgrade(BattleCharacterModel battleCharacterModel, ICarUpgradeReadAdapter<T> readAdapter, CarUpgradesSlotsModel carUpgradesSlotsModel, CarDescription carDescription, IInventoryItemMoveContext fromContext, CarUpgradeMoveContext toContext, out IInventorySlotModel toInventorySlot) { }

	private bool CanSwapWithIInventory(IInventoryItemMoveContext firstFromContext, IItemMoveContext firstToContext, IItemMoveContext secondFromContext, out IInventorySlotModel outSlot, Func<IItemActionModel, IItemActionModel, IItemActionModel, IItemActionModel, Boolean> canSwap) { }

	public bool CanUnloadAmmo(IItemMoveContext moveContext) { }

	public bool CanUnset(IItemMoveContext moveContext) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> CarUpgradeSlotToCarUpgradeSlot(CarUpgradeMoveContext from, CarUpgradeMoveContext to) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> CarUpgradeSlotToInventory(CarUpgradeMoveContext from, IInventoryItemMoveContext to) { }

	public bool CheckBuyerSell(IItemMoveContext from, out Type errorType) { }

	private bool CheckMove(IItemActionModel fromModel, IItemActionModel toModel, int count) { }

	private bool CheckMoveCarUpgradeToInventory(IItemActionModel from, IItemActionModel to, int count) { }

	private bool CheckMoveToInventoryForSwapBackpackAndBelt(InventoryItemDescription currentItem, InventoryItemDescription newItem, IInventorySlotModel inventorySlotModel, IInventoryModel inventory) { }

	private bool CheckSetItemInInventorySlot(IItemMoveContext toSlot, InventoryItemDescription itemDescription) { }

	private bool CheckSwap(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination) { }

	private bool CheckSwapCarUpgradesWithInventory(IItemActionModel firstModel, IItemActionModel secondModelDestination, IItemActionModel secondModel, IItemActionModel firstModelDestination) { }

	private bool CheckUnsetInventorySlot(IItemMoveContext from, out InventoryItemDescription item) { }

	private bool CheckUpgradeSlotsExist(ICarUpgradeReadAdapter<T> adapter, CarUpgradesSlotsModel upgradeSlots, CarDescription carDescription, int fromSlotIndex, int toSlotIndex) { }

	private int CountForFullStack(int moveCount, int haveCount, int stackSize) { }

	private IInventoryItemMoveContext CreateIInventoryItemMoveContext(IInventoryItemMoveContext context, IInventorySlotModel slot) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> DefenseBlockSlotToDefenseBlockSlot(DefenseBlockItemMoveContext<T> from, DefenseBlockItemMoveContext<T> to) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> DefenseBlockSlotToInventory(DefenseBlockItemMoveContext<T> from, IInventoryItemMoveContext to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter) { }

	public bool EnoughMoneyToBuy(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription itemDescription, int count) { }

	private bool EquipInventoryToEquip(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count) { }

	private bool EquipInventoryToPocket(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count) { }

	private int FillCommandsForEquip(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int durability) { }

	private void FillCommandsForInventory(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, int count) { }

	private int FillCommandsForInventoryStackable(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int count) { }

	private int FillCommandsForPocket(int entityId, IItemActionModel fromModel, InventorySlotDescription fromSlot, InventoryItemDescription item, int count) { }

	private bool FindCarUpgradeSlotForMove(IItemMoveContext from, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradeType carUpgradeType, out int slotIndex) { }

	private bool FindInventorySlotForMove(IItemMoveContext fromContext, out IInventorySlotModel slot, out int count, IInventoryItemMoveContext startContext, IInventoryItemMoveContext[] toContexts) { }

	private bool FindInventorySlotForMove(IItemMoveContext fromContext, int startX, int startY, out IInventorySlotModel slot, out int count) { }

	private bool FindInventorySlotForMove(IItemMoveContext fromContext, int startX, int startY, IInventory currentInventoryModel, out IInventorySlotModel slot, out int count) { }

	private bool FindInventorySlotForSwapEquip(EquipItemMoveContext fromContext, IItemMoveContext newItemContext, out IInventorySlotModel foundSlot) { }

	private ValueTuple<Boolean, Int32> FindItemInRectangle(IInventoryModel inventory, InventoryItemDescription item, int slotX, int slotY, IInventorySlotModel ignoreSlot) { }

	private bool FindPlotLootSlotForMove(IItemMoveContext fromContext, int startX, int startY, IInventoryModel inventoryModel, int entityId, out IInventorySlotModel slot, out int count) { }

	private bool FindPocketSlotForMove(IItemMoveContext fromContext, out IItemMoveContext resultContext, out int count) { }

	public CachedItemActionModel get_CachedItemActionModel() { }

	public RealmVersion get_RealmVersion() { }

	private IEquipSlotModel GetEmptyEquipSlotForEquip(IEquipSlotsModel equipSlots, InventoryItemDescription item, int durability) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> IInventoryToIInventory(IInventoryItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> IInventoryToSlot(IInventoryItemMoveContext fromContext, IItemMoveContext toContext, int count) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> InventoryToCarUpgradeSlot(IInventoryItemMoveContext from, CarUpgradeMoveContext to) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> InventoryToDefenseBlockSlot(IInventoryItemMoveContext from, DefenseBlockItemMoveContext<T> to, IPlotBuildingDefenseBlockModuleAdapter<T> adapter) { }

	public bool IsBusySlot(IItemMoveContext context) { }

	private bool IsPerfectFit(IItemMoveContext from, T slot, ref T fitSlot) { }

	private bool IsPerfectFit(IItemMoveContext from, InventoryItemDescription itemDescription, ref InventoryItemDescription fitItemDescription, out bool isChangeFitItem) { }

	private static bool IsSplitAllowedFrom(IItemMoveContext fromContext) { }

	private bool IsTraderCanBuyItemCategoryOnLocation(LocationNpcDescription trader, BuyItemSlotModel item) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> SlotToCollection(IItemMoveContext fromContext, CollectionItemMoveContext toContext) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> SlotToIInventory(IItemMoveContext fromContext, IInventoryItemMoveContext toContext, int count) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> SlotToSlot(IItemMoveContext from, IItemMoveContext to, int count) { }

	public bool TakeItems(List<ExternalItemMoveContext> fromContexts, out TakeItemAction action, out Type errorType) { }

	private bool TraderHasSlotToBuy(InventoryItemDescription inventoryItemDescription, out IItemMoveContext toContext) { }

	private ValueTuple<Boolean, Boolean, IInventorySlotModel, IInventorySlotModel, IInventorySlotModel, Int32, Type> TraderToSlot(TraderItemMoveContext fromContext, IItemMoveContext toContext, int count) { }

	public bool TryBuyerSell(IItemMoveContext from, Buyer buyer, ItemMoveModel itemMoveModel, out Type errorType) { }

	public bool TryFastMoveFromCopRewardBox(IItemMoveContext from, ItemMoveModel itemMoveModel, out Type errorType) { }

	public bool TryFastMoveInBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out Type errorType) { }

	public bool TryFastMoveInCarBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, CarBenchSlotsModel carBenchSlotsModel, out Type errorType) { }

	public bool TryFastMoveInCarUpgrades(IItemMoveContext from, ItemMoveModel itemMoveModel, CarUpgradesSlotModel carUpgradesSlotModel, CarUpgradesHolderTypeDescription holderType, out Type errorType) { }

	public bool TryFastMoveInCollect(IItemMoveContext from, ItemMoveModel itemMoveModel, CollectionInventoryModel inventory, EnumValue<CollectionTableSlotDescription> collectionTableSlot) { }

	public bool TryFastMoveInDefenseBlock(IItemMoveContext from, ItemMoveModel itemMoveModel, BuilderSlotsModel inventoryModelsBuilderSlotsModel, out Type errorType) { }

	public bool TryFastMoveInHelicopterBuilder(IItemMoveContext from, ItemMoveModel itemMoveModel, HelicopterBenchSlotsModel helicopterBenchSlotsModel, out Type errorType) { }

	public bool TryFastMoveInIInventory(IItemMoveContext from, ItemMoveModel itemMoveModel, IInventory currentInventoryModel, out Type errorType) { }

	public bool TryFastMoveInLaunderingMoneyWorkbench(IItemMoveContext from, ItemMoveModel itemMoveModel, int entityId, out Type errorType) { }

	public bool TryFastMoveInPlotLoot(IItemMoveContext from, ItemMoveModel itemMoveModel, IInventoryModel inventoryModel, int entityId, out Type errorType) { }

	public bool TryFastMoveInRoulette(ChipsItemMoveContext from, ItemMoveModel itemMoveModel, out Type errorType) { }

	public bool TryGetMoveToSlot(InventoryItemDescription item, int count, out IItemMoveContext toContext, bool checkEquip = true, bool checkPockets = true, bool checkInventory = true, Nullable<Boolean> checkOnlyEmptySlots = null) { }

	public bool TryGetSlotToSplit(IItemMoveContext fromContext, int count, out IItemMoveContext toContext, out Type errorType) { }

	private bool TryTakeItem(ExternalItemMoveContext fromContext, out int addedCommandsCount) { }

	public bool TryTraderBuy(BattleCharacterModel battleCharacterModel, TraderItemMoveContext from, int buyCount, ItemMoveModel itemMoveModel, ShopSplitModel shopSplitModel, bool instantly, out Type errorType) { }

	public bool TryTraderBuy(TraderItemMoveContext from, int buyCount, IItemMoveContext toContext, ItemMoveModel itemMoveModel, ShopSplitModel shopSplitModel, bool instantly, out Type errorType) { }

	private bool UnequipSlotToInventory(IItemMoveContext fromContext, out IItemMoveContext toContext, out int count) { }

}

