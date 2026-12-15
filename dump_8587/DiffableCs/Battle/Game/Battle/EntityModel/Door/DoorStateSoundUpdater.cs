namespace Game.Battle.EntityModel.Door;

public class DoorStateSoundUpdater : IStoppedUpdater
{
	private readonly DoorModel _serverModel; //Field offset: 0x10
	private readonly DoorEntityView _view; //Field offset: 0x18
	private readonly Vector3 _viewForward; //Field offset: 0x20
	private readonly Vector3 _portalCenter; //Field offset: 0x2C
	private readonly DoorViewDescription _doorViewDescription; //Field offset: 0x38
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x40
	private readonly bool _hasSoundPortal; //Field offset: 0x48
	private DoorStateDescription _doorState; //Field offset: 0x50
	private bool _isSoundPortalOpened; //Field offset: 0x58

	public DoorStateSoundUpdater(DoorModel serverModel, DoorEntityView view, DoorViewDescription doorViewDescription, SoundEmitter soundEmitter) { }

	private bool GetIsBreakableColliderSetBroken() { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateDoorState() { }

	private void UpdateSoundPortalState() { }

}

