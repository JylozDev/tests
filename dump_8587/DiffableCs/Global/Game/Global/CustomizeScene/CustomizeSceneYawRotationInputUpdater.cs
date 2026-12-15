namespace Game.Global.CustomizeScene;

public class CustomizeSceneYawRotationInputUpdater : IUpdater
{
	private readonly CharacterRotationModel _characterRotationModel; //Field offset: 0x10
	private readonly SceneRotationInputModel _sceneRotationInputModel; //Field offset: 0x18
	private CustomizeSceneRotationModel _lastYawRotationModel; //Field offset: 0x20
	private bool _wasDraggedLastFrame; //Field offset: 0x28

	public CustomizeSceneYawRotationInputUpdater(CharacterRotationModel characterRotationModel, SceneRotationInputModel sceneRotationInputModel) { }

	public override void Update() { }

}

