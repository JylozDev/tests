namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterRotationSceneModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly CharacterRotationModel _characterRotationModel; //Field offset: 0x20
	private readonly SkinCenterSceneView _sceneView; //Field offset: 0x28

	public SkinCenterRotationSceneModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView view) { }

	private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetCharacterRotation(CharacterSexDescription sexDescription) { }

	private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetPackPreviewRotation() { }

	private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetRotation(SkinCenterTab tab) { }

	public override void Update() { }

}

