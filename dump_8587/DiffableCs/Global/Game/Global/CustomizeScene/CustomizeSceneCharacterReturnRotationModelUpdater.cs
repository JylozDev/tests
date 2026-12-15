namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterReturnRotationModelUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private readonly ICustomizeSceneRotationView _rotationView; //Field offset: 0x18

	public CustomizeSceneCharacterReturnRotationModelUpdater(CustomizeSceneRotationModel rotationModel, ICustomizeSceneRotationView rotationView) { }

	public override void Update() { }

	private void UpdateAutoReturn(float deltaTime) { }

}

