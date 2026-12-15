namespace Game.Battle.Observer;

public class BattleObserverMoveInputUpdater : IUpdater
{
	private readonly InputAction _moveAction; //Field offset: 0x10
	private readonly InputAction _downAction; //Field offset: 0x18
	private readonly InputAction _upAction; //Field offset: 0x20
	private readonly InputAction _moveAcceleration; //Field offset: 0x28
	private readonly ObserverInputModel _observerModel; //Field offset: 0x30
	private Vector3 _worldPosition; //Field offset: 0x38
	private Vector3 _worldPositionLerp; //Field offset: 0x44

	public BattleObserverMoveInputUpdater(ObserverActions actions, ObserverInputModel observerModel) { }

	public override void Update() { }

}

