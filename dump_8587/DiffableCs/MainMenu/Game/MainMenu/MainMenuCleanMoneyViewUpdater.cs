namespace Game.MainMenu;

public class MainMenuCleanMoneyViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public GlobalModel globalModel; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

	}

	private readonly MoneyView _moneyView; //Field offset: 0x10
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x18
	private readonly MoneyViewUpdater _moneyUpdater; //Field offset: 0x20
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x28
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x30
	private readonly ScreenOpenChecker _checker; //Field offset: 0x38
	private bool _wasActive; //Field offset: 0x40

	private bool IsActiveBySkinCenterDialog
	{
		private get { } //Length: 202
	}

	public MainMenuCleanMoneyViewUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable) { }

	private bool get_IsActiveBySkinCenterDialog() { }

	private bool IsActive() { }

	public override void Update() { }

}

