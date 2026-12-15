namespace Game.Battle.TaxPoint.Updaters;

public class ConquestTaxPointIconUiUpdater : IUpdater
{
	private readonly IconNotificationModel _notificationModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly BattleModeDescription _battleMode; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private bool _isReady; //Field offset: 0x40

	public ConquestTaxPointIconUiUpdater(GlobalModel globalModel, IconNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode) { }

	private bool IsClanBattle() { }

	private bool IsReady() { }

	public override void Update() { }

}

