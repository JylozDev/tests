namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterCharacterRotationResetOnSexSwitchModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private CharacterSexDescription _wasSex; //Field offset: 0x20

	public SkinCenterCharacterRotationResetOnSexSwitchModelUpdater(SkinCenterDialogModel dialogModel) { }

	public override void Update() { }

}

