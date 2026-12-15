namespace Game.Battle.Laptop.ShopBuy;

public class LaptopFiltersViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public int tabIndex; //Field offset: 0x10
		public LaptopFiltersViewUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public int subTabIndex; //Field offset: 0x10
		public LaptopFiltersViewUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass8_1() { }

		internal void <.ctor>b__2() { }

	}

	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x18
	private readonly LaptopDialogView _view; //Field offset: 0x20
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x28
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x30
	private readonly IUpdater _updater; //Field offset: 0x38
	private readonly bool _isCategoryTrader; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"filter", "subFilter"})]
	private ValueTuple<Int32, Int32> _selectedFilter; //Field offset: 0x44

	public LaptopFiltersViewUpdater(TraderInventoryDescription description, GlobalUISoundModel uiSoundModel, LaptopDialogModel dialogModel, LaptopDialogView view, SettlementBonusModel settlementBonusModel, PlayerEntityModel playerEntityModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void ChangeFilter(int filterIndex) { }

	private void ChangeSubFilter(int subFilterIndex) { }

	public override void Update() { }

	private void UpdateBonus() { }

	private void UpdateTabActive() { }

}

