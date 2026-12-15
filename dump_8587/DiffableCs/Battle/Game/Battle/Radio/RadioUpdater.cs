namespace Game.Battle.Radio;

public class RadioUpdater : IUpdater
{
	private enum RadioState : int
	{
		Play = 0,
		NextTrack = 1,
		Pause = 2,
	}

	private readonly GameObject _soundEmitter; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly RadioStationViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly StateElementBase _radioState; //Field offset: 0x28
	private readonly RadioNotificationView _radioNotificationView; //Field offset: 0x30
	private readonly IScheduler _scheduler; //Field offset: 0x38
	private readonly IChangeBufferValue<Boolean> _streamerMode; //Field offset: 0x40
	private RadioStationDescription _currentRadioStationDescription; //Field offset: 0x48

	public RadioUpdater(GameObject soundEmitter, IBattleEntitiesModel battleEntitiesModel, RadioNotificationView radioNotificationView, RadioStationViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, StateElementBase radioState, IScheduler scheduler, IChangeBufferValue<Boolean> streamerMode) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void DisableRadio() { }

	private void StopRadio() { }

	public override void Update() { }

	private void UpdateState(RadioStationDescription radioStationDescription) { }

}

