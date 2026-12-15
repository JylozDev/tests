namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorSoundUpdater : IStoppedUpdater
{
	private readonly SafeDoorView _view; //Field offset: 0x10
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x18
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x20
	private readonly SafeDoorViewDescription _safeDoorViewDescription; //Field offset: 0x28
	private readonly BuildingResetTimeModel _resetTimeModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private bool _isUnlocked; //Field offset: 0x40
	private bool _isProcessing; //Field offset: 0x41
	private long _lastResetTimeTs; //Field offset: 0x48

	public SafeDoorSoundUpdater(SafeDoorView view, BattleModel battleModel, SafeDoorModel safeDoorModel, BuildingResetTimeModel resetTimeModel, SafeDoorViewDescription safeDoorViewDescription, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateDrillProcessing(bool isDrillTakenOff) { }

	private void UpdateRoomPortal() { }

}

