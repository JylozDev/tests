namespace Game.Battle.UiUpdater;

public class DeferredAlarmUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly Event _alarmTimerAbortion; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly DeferredAlarmView _view; //Field offset: 0x28
	private readonly Event _alarmTimerStart; //Field offset: 0x30
	private readonly Event _alarmTimerTick; //Field offset: 0x38
	private readonly Event _alarmTimerEnd; //Field offset: 0x40
	private readonly RTPC _alarmCountdown; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private long _timeLeft; //Field offset: 0x58
	private bool _isActive; //Field offset: 0x60

	public DeferredAlarmUpdater(IBattleEntitiesModel battleEntitiesModel, DeferredAlarmView view, INow now, GameObject soundEmitter, BattleUISoundsViewDescription soundsDescription, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	private float RoundF(float time) { }

	public override void Update() { }

}

