namespace Game.Global.Clan.ProtectionSchedule;

public class ProtectionScheduleTooltipUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x20
	private readonly ProtectionContext _protectionContext; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly ProtectionScheduleTooltipView _tooltipView; //Field offset: 0x40
	private readonly ClanBattleAuctionPeriodConfig _periodConfig; //Field offset: 0x48
	private readonly ClanBattlePhaseTimesConfig _phaseTimesConfig; //Field offset: 0x50
	private readonly List<IDisposableContent`1<ProtectionScheduleTimePanelView>> _timePanels; //Field offset: 0x58
	private int _startOffsetIndex; //Field offset: 0x60
	private long _nextRefreshTs; //Field offset: 0x68
	private bool _isOpen; //Field offset: 0x70

	public ProtectionScheduleTooltipUpdater(InputModel inputModel, ClanModel clanModel, RealmInfoModel realmInfoModel, ProtectionContext protectionContext, int schedulesCount, INow now, GlobalUISoundModel uiSoundModel, ProtectionScheduleTooltipView tooltipView, IComponentInstantiateContent<ProtectionScheduleTimePanelView> timePanelTemplate, IRegisterDisposable disposable) { }

	private void ClearTimePanels() { }

	private static TimeSpan GetLocalTimeOfDay(long ts) { }

	private static PhaseState GetPhaseState(long phaseEndTs, long now) { }

	private int GetStartOffsetIndex() { }

	private void RefreshOnPhaseEnd(long phaseEndTs, long now) { }

	private void RefreshTimePanels(long now) { }

	public override void Update() { }

}

