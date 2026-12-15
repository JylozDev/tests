namespace Game.Global.CustomizeScene;

public class CharacterRotationModel
{
	private CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private ICustomizeSceneRotationView _rotationView; //Field offset: 0x18

	public CharacterRotationModel() { }

	public void SetCharacterRotation(CustomizeSceneRotationModel rotationModel, ICustomizeSceneRotationView rotationView) { }

	public bool TryGetCharacterRotation(out CustomizeSceneRotationModel rotationModel, out ICustomizeSceneRotationView rotationView) { }

}

