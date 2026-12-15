namespace Game.Global.UI.SkinCenter;

public class SkinCenterRequestingCharacterTabModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18

	public SkinCenterRequestingCharacterTabModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel) { }

	public override void Update() { }

}

