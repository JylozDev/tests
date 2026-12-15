namespace Game.Battle.Observer;

public class BattleObserverCameraUpdater : IUpdater
{
	private readonly ObserverInputModel _observerModel; //Field offset: 0x10
	private readonly Transform _cameraTransform; //Field offset: 0x18
	private readonly Camera _camera; //Field offset: 0x20
	private float _fovLerp; //Field offset: 0x28

	public BattleObserverCameraUpdater(BattleScreenView battleScreenView, ObserverInputModel observerModel) { }

	public override void Update() { }

}

