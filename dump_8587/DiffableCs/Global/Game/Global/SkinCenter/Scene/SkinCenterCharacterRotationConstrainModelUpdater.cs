namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCharacterRotationConstrainModelUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private readonly SkinCenterRotationConstrainView _constrainView; //Field offset: 0x18

	public SkinCenterCharacterRotationConstrainModelUpdater(CustomizeSceneRotationModel rotationModel, SkinCenterRotationConstrainView constrainView) { }

	public override void Update() { }

}

