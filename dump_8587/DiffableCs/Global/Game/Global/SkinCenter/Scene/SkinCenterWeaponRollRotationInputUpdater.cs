namespace Game.Global.SkinCenter.Scene;

public class SkinCenterWeaponRollRotationInputUpdater : IUpdater
{
	private readonly SkinCenterRotationView _rollRotationView; //Field offset: 0x10
	private readonly SkinCenterDelayedRotationResetView _delayedRotationResetView; //Field offset: 0x18
	private readonly SceneRotationInputModel _rotationInputModel; //Field offset: 0x20
	private readonly CustomizeSceneRotationModel _rollRotationModel; //Field offset: 0x28
	private float _resetDelay; //Field offset: 0x30

	public SkinCenterWeaponRollRotationInputUpdater(SkinCenterRotationView rollRotationView, SkinCenterDelayedRotationResetView delayedRotationResetView, SceneRotationInputModel rotationInputModel, CustomizeSceneRotationModel rollRotationModel) { }

	public override void Update() { }

}

