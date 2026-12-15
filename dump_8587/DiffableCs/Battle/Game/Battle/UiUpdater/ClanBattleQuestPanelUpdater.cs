namespace Game.Battle.UiUpdater;

public class ClanBattleQuestPanelUpdater : IUpdater
{
	private const long _criticalTime = 300000; //Field offset: 0x0
	private const long _minShowTime = 2000; //Field offset: 0x0
	private readonly ClanBattleQuestPanelView _view; //Field offset: 0x10
	private readonly BattleModeDescription _battleMode; //Field offset: 0x18
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x20
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly ClanBattleViewDescription _clanBattleViewDescription; //Field offset: 0x38
	private bool _isAttacker; //Field offset: 0x40
	private long _milliseconds; //Field offset: 0x48
	private PhaseState _phaseState; //Field offset: 0x50
	private LocalizedString _phaseLocalizeString; //Field offset: 0x58
	private bool _isChange; //Field offset: 0x60
	private long _lastChangePhase; //Field offset: 0x68

	public ClanBattleQuestPanelUpdater(ClanBattleQuestPanelView view, BattleModeDescription battleMode, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, INow now, ClanBattleViewDescription clanBattleViewDescription) { }

	private PhaseState GetPhaseState(ClanBattlePhaseDescription phase, long milliseconds) { }

	private TypeState GetTypeState(bool isAttacker, PhaseState phaseState) { }

	public override void Update() { }

	private void UpdateData() { }

	private void UpdateView() { }

}

