namespace Game.Battle.Ui.HUD;

public class BattleMoneyUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x10
		public BattleMoneyUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal ValueTuple<Int32, Nullable`1<Int32>> <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly ScreenOpenChecker _screensForCopSalaryCloseChecker; //Field offset: 0x10
	private readonly ScreenOpenChecker _screensToHideChecker; //Field offset: 0x18
	private readonly ScreenOpenChecker _screensForClanCashChecker; //Field offset: 0x20
	private readonly ScreenOpenChecker _screensForCleanMoneyChecker; //Field offset: 0x28
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x30
	private readonly RectTransform _notificationHudContainer; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly MoneyView _cleanMoneyView; //Field offset: 0x48
	private readonly MoneyView _copSalaryView; //Field offset: 0x50
	private readonly MoneyView _clanCashView; //Field offset: 0x58
	private readonly MoneyViewUpdater _cleanMoneyUpdater; //Field offset: 0x60
	private readonly ClanModel _clanModel; //Field offset: 0x68
	private readonly RectTransform _cleanMoneyRect; //Field offset: 0x70
	private readonly Transform _cleanMoneyParentContainer; //Field offset: 0x78
	private readonly Transform _clanCashParentContainer; //Field offset: 0x80
	private readonly bool _checkActiveOnMapInfo; //Field offset: 0x88
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x90
	private readonly MailDialogModel _mailDialogModel; //Field offset: 0x98
	private readonly bool _hasBribes; //Field offset: 0xA0
	private bool _showCopSalary; //Field offset: 0xA1
	private bool _clanCashOnTop; //Field offset: 0xA2
	private bool _cleanMoneyShown; //Field offset: 0xA3
	private Nullable<Boolean> _cleanMoneyOnTop; //Field offset: 0xA4

	private bool IsActiveBySkinCenterDialog
	{
		private get { } //Length: 213
	}

	public BattleMoneyUpdater(MapDialogModel mapDialogModel, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, MoneyView cleanMoneyView, MoneyView copSalaryView, MoneyView clanCashView, IComponentInstantiateContent<ResourcePopupView> popupContent, UiContainersView uiContainersView, bool checkActiveOnMapInfo, IRegisterDisposable registerDisposable) { }

	private bool get_IsActiveBySkinCenterDialog() { }

	private bool IsActive(BattleCharacterState state) { }

	private bool IsOfferingBribe(BattleCharacterModel model) { }

	private bool NeedHide() { }

	private bool NeedShowCleanMoney() { }

	private void SetCleanMoneyOnTop(bool onTop) { }

	public override void Update() { }

	private void UpdateClanCash() { }

	private void UpdateCleanMoney() { }

}

