namespace Game.Global.CustomizeScene;

public class CustomizeSceneRotationYawViewUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private readonly Transform _view; //Field offset: 0x18
	private float _lastRotation; //Field offset: 0x20

	public CustomizeSceneRotationYawViewUpdater(CustomizeSceneRotationModel rotationModel, Transform view) { }

	public override void Update() { }

	private void UpdateRotation() { }

}

