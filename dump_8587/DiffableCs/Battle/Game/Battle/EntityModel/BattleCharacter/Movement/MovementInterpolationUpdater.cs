namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class MovementInterpolationUpdater : UpdaterPoolItem, IUpdater
{
	private IDataTickModel _dataTickModel; //Field offset: 0x20
	private ITransformModel _transformModel; //Field offset: 0x28
	private SetMovementModel _setMovement; //Field offset: 0x30
	private MovementTimeline _timeline; //Field offset: 0x38
	private TimeModel _timeModel; //Field offset: 0x40
	private long _tickIndex; //Field offset: 0x48

	public MovementInterpolationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MovementInterpolationUpdater Init(IDataTickModel dataTickModel, ITransformModel transformModel, SetMovementModel setMovement, MovementTimeline timeline, TimeModel timeModel) { }

	protected virtual void OnUpdate() { }

}

