namespace Game.Battle.Trunk;

public class TrunkViewTabInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>, Boolean> <>9__11_0; //Field offset: 0x8
		public static Func<CargoInventorySlotModel, Boolean> <>9__11_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <GetImportantTab>b__11_0(KeyValuePair<InventorySlotDescription, IInventorySlotModel> slot) { }

		internal bool <GetImportantTab>b__11_1(CargoInventorySlotModel slot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ChosenTabView<TrunkTab> tabView; //Field offset: 0x10
		public TrunkViewTabInputUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly int _entityId; //Field offset: 0x10
	private readonly TrunkDialogView _trunkDialogView; //Field offset: 0x18
	private readonly InventoryDialogTabsModel _inventoryModelsInventoryTabsModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly IUpdater _updater; //Field offset: 0x30
	private readonly TrunkModel _trunkModel; //Field offset: 0x38
	private TrunkTab _lastTab; //Field offset: 0x40

	public TrunkViewTabInputUpdater(int entityId, TrunkModel trunkModel, TrunkDialogView trunkDialogView, IInventoryModel inventoryModel, InventoryDialogTabsModel inventoryModelsInventoryTabsModel, CargoInventoryModel cargoInventoryModel, GlobalUISoundModel uiSoundModel) { }

	private TrunkTab GetImportantTab(IInventorySlotsModel inventorySlots, CargoInventoryModel cargoInventoryModel) { }

	private void OnBaggageTabClicked() { }

	private void OnCargoTabClicked() { }

	private void OnTabClicked(TrunkTab trunkTab) { }

	private void SetCurrentTab(TrunkTab tab) { }

	public override void Update() { }

	private void UpdateTabActive() { }

	private void UpdateTabView() { }

}

