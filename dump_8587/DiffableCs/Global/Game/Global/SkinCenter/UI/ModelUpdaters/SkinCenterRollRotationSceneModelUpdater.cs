namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterRollRotationSceneModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneView _sceneView; //Field offset: 0x18
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x20
	private readonly CharacterRotationModel _rollCharacterRotationModel; //Field offset: 0x28

	public SkinCenterRollRotationSceneModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView sceneView) { }

	private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetRotation(SkinCenterTab tab) { }

	public override void Update() { }

}

