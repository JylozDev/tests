namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class RotationInterpolationUpdater : UpdaterPoolItem, IUpdater
{
	private IDataTickModel _dataTickModel; //Field offset: 0x20
	private ITransformModel _snapshotModel; //Field offset: 0x28
	private IRotationModel _resultModel; //Field offset: 0x30
	private RotationTimeline _timeline; //Field offset: 0x38
	private TimeModel _time; //Field offset: 0x40
	private INow _interpolationNow; //Field offset: 0x48
	private long _tickIndex; //Field offset: 0x50

	public RotationInterpolationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void GetOrientationSnapshot(ITransformModel transformModel, out Quaternion snapshot) { }

	public RotationInterpolationUpdater Init(IDataTickModel dataTickModel, ITransformModel snapshotModel, IRotationModel resultModel, RotationTimeline timeline, TimeModel time, INow interpolationNow) { }

	protected virtual void OnUpdate() { }

}

