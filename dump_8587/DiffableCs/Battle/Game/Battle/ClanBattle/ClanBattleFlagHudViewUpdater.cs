namespace Game.Battle.ClanBattle;

public class ClanBattleFlagHudViewUpdater : IUpdater
{
	private readonly ClanBattleTeamsCacheModel _teamsCacheModel; //Field offset: 0x10
	private readonly ClanBattleFlagHudView _view; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x28
	private float _progressValue; //Field offset: 0x30
	private bool _isCaptureTextActive; //Field offset: 0x34
	private bool _isVisible; //Field offset: 0x35

	public ClanBattleFlagHudViewUpdater(ClanBattleTeamsCacheModel teamsCacheModel, ClanBattleFlagHudView view, IBattleEntitiesModel battleEntitiesModel, ClanBattleModel clanBattleModel) { }

	private bool IsVisible(PlayerEntityModel player) { }

	public override void Update() { }

}

