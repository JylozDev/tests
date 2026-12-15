namespace Game.Battle.ClanBattle;

public class ClanBattleResultNotificationViewUpdater : IUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly ClanBattleResultNotificationView _notificationView; //Field offset: 0x18
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x20
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly ScreenOpenChecker _checker; //Field offset: 0x30
	private ClanBattlePhaseDescription _wasPhase; //Field offset: 0x38
	private bool _hasWinner; //Field offset: 0x40

	public ClanBattleResultNotificationViewUpdater(ClanBattleModel clanBattleModel, ITopBattleUIView topBattleUIView, GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	public override void Update() { }

}

