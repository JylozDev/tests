namespace Game.Global.SkinCenter.Scene;

public class SkinCenterRotationYawRollViewUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _yawRotationModel; //Field offset: 0x10
	private readonly CustomizeSceneRotationModel _rollRotationModel; //Field offset: 0x18
	private readonly Transform _transform; //Field offset: 0x20
	private float _lastYawRotation; //Field offset: 0x28
	private float _lastRollRotation; //Field offset: 0x2C

	public SkinCenterRotationYawRollViewUpdater(CustomizeSceneRotationModel yawRotationModel, CustomizeSceneRotationModel rollRotationModel, Transform transform) { }

	public override void Update() { }

	private void UpdateRotation() { }

}

