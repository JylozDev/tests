namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerSoundUpdater : IStoppedUpdater
{
	private readonly KinematicObjectsControllerClientModel _clientModel; //Field offset: 0x10
	private readonly KinematicObjectsControllerView _view; //Field offset: 0x18
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x20
	private bool _soundPlayed; //Field offset: 0x28
	private bool _wasMoving; //Field offset: 0x29
	private float _wasNormalizedPosition; //Field offset: 0x2C
	private Nullable<Boolean> _wasIncreasing; //Field offset: 0x30

	public KinematicObjectsControllerSoundUpdater(KinematicObjectsControllerClientModel clientModel, KinematicObjectsControllerView view, SoundEmitter soundEmitter, IRegisterDisposable registerDisposable) { }

	private void SetPortalState(bool isActive) { }

	public override void Stop() { }

	private void StopMovingSound() { }

	public override void Update() { }

	private void UpdateEndMovingEvents() { }

	private void UpdateMovingEvent() { }

	private void UpdateStartMovingEvents() { }

}

