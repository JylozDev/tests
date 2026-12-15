namespace Game.MainMenu;

public class MainMenuCryptoMoneyViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GlobalModel globalModel; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

	}

	private readonly MoneyView _moneyView; //Field offset: 0x10
	private readonly MoneyViewUpdater _moneyUpdater; //Field offset: 0x18
	private readonly ScreenOpenChecker _checker; //Field offset: 0x20
	private bool _wasActive; //Field offset: 0x28

	public MainMenuCryptoMoneyViewUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

