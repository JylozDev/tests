namespace Game.Realm.Map.InfoPanel;

public class InfoPanelDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public GlobalModel globalModel; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly PartyModel _partyModel; //Field offset: 0x28
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x30
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private readonly InputModel _surrenderToFedsInputModel; //Field offset: 0x48
	private readonly FeatureTogglesScriptableObject _featureToggles; //Field offset: 0x50
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x58
	private readonly LocationConnectionLimitNotifier _connectionLimitNotifier; //Field offset: 0x60
	private bool _isInProgress; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x70

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public InfoPanelDialogInputHandler(GlobalModel globalModel, RealmModel realmModel, InputActions inputActions, NetworkStatusModel networkStatusModel, IRoomConnection regionUser, RealmInfoPanelDialogView view, ClanLocalization clanLocalization, bool isMovableDialog, GlobalLocalizationKeys globalLocalizationKeys, FeatureTogglesScriptableObject featureToggles, GeneralContextActionRules contextActionRules, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void CloseDialog() { }

	private void EnterBattle(bool isPartyButton) { }

	private void EnterBattleWithParty() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private bool IsSelfSettlement(SectorDescription sector, SettlementDescription settlement) { }

	private void OnEnterButtonClicked() { }

	private void OnPartyButtonClicked() { }

	private void OnPrisonButtonClicked() { }

	private void OnSoloButtonClicked() { }

	private void OpenBuySettlementDialog() { }

	private void ReportSettlementName() { }

	private bool TryNotifyConnectionLimit(bool isPartyEnter) { }

	private void VisitLocation(PlaytestVisitCityMode cityMode) { }

}

