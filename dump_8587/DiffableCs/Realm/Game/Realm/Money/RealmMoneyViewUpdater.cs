namespace Game.Realm.Money;

public class RealmMoneyViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public RealmMoneyViewUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x10
	private readonly MoneyView _view; //Field offset: 0x18
	private readonly MoneyViewUpdater _cleanMoneyUpdater; //Field offset: 0x20
	private readonly MoneyView _clanCashView; //Field offset: 0x28
	private readonly ClanModel _clanModel; //Field offset: 0x30
	private readonly RectTransform _cleanMoneyRect; //Field offset: 0x38
	private readonly Transform _cleanMoneyParentContainer; //Field offset: 0x40
	private readonly Transform _clanCashParentContainer; //Field offset: 0x48
	private readonly RectTransform _notificationHudContainer; //Field offset: 0x50
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x58
	private readonly MailDialogModel _mailDialogModel; //Field offset: 0x60
	private readonly ScreenOpenChecker _checkerForCleanMoney; //Field offset: 0x68
	private readonly ScreenOpenChecker _checkerForClanCash; //Field offset: 0x70
	private bool _cleanMoneyShown; //Field offset: 0x78
	private Nullable<Boolean> _cleanMoneyOnTop; //Field offset: 0x79
	private bool _clanCashOnTop; //Field offset: 0x7B

	private bool IsActiveBySkinCenterDialog
	{
		private get { } //Length: 207
	}

	public RealmMoneyViewUpdater(GlobalModel globalModel, RealmModel realmModel, MoneyView view, MoneyView clanCashView, IComponentInstantiateContent<ResourcePopupView> popupContent, UiContainersView uiContainersView, IRegisterDisposable registerDisposable) { }

	private bool get_IsActiveBySkinCenterDialog() { }

	private void SetCleanMoneyOnTop(bool onTop) { }

	public override void Update() { }

	private void UpdateClanCash() { }

	private void UpdateCleanMoney() { }

}

