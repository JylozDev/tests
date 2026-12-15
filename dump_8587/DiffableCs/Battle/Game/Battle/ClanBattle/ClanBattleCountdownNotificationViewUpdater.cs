namespace Game.Battle.ClanBattle;

public class ClanBattleCountdownNotificationViewUpdater : IUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly CountdownNotificationView _view; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly RTPC _clanBattleStartCooldownTime; //Field offset: 0x38
	private readonly float _secondsToShowCountdown; //Field offset: 0x40
	private float _seconds; //Field offset: 0x44

	public ClanBattleCountdownNotificationViewUpdater(ClanBattleModel clanBattleModel, CountdownNotificationView view, IRegisterDisposable registerDisposable, INow now, IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, BattleUISoundsViewDescription soundsDescription, float secondsToShowCountdown) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

