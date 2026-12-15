namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterContextsLastCanApplyModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18

	public SkinCenterContextsLastCanApplyModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel) { }

	public override void Update() { }

	private void UpdateCanApply(ITemporaryIdentified temporaryEnumValue) { }

}

