namespace Game.Battle.TaxPoint.Updaters;

public class TaxPointIconUiUpdater : IUpdater
{
	private readonly IconNotificationModel _notificationModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly BattleModeDescription _battleMode; //Field offset: 0x20
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly SettlementOwnersModel _settlementsOwnersModel; //Field offset: 0x38
	private int _count; //Field offset: 0x40

	public TaxPointIconUiUpdater(GlobalModel globalModel, IconNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode) { }

	private int GetTaxCount() { }

	private bool IsClanBattle() { }

	public override void Update() { }

}

