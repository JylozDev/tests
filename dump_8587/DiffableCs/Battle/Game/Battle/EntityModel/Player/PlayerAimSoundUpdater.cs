namespace Game.Battle.EntityModel.Player;

public class PlayerAimSoundUpdater : IUpdater
{
	private const long AimSoundDelay = 500; //Field offset: 0x0
	private readonly TimeModel _timeModel; //Field offset: 0x10
	private readonly AimStateModel _aimStateModel; //Field offset: 0x18
	private readonly Event _aimEnter; //Field offset: 0x20
	private readonly Event _aimExit; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private long _oldTs; //Field offset: 0x38
	private AimStateDescription _oldState; //Field offset: 0x40

	public PlayerAimSoundUpdater(TimeModel timeModel, AimStateModel aimStateModel, GameObject soundEmitter, Event aimEnter, Event aimExit) { }

	private void PlayAimSound() { }

	public override void Update() { }

}

