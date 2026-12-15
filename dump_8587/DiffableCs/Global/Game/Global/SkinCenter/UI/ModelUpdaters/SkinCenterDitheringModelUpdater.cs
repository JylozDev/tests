namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterDitheringModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private SkinCenterTab _lastTab; //Field offset: 0x18
	private CharacterSexDescription _lastSex; //Field offset: 0x20
	private string _lastPreviewItemId; //Field offset: 0x28
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x30

	public SkinCenterDitheringModelUpdater(SkinCenterDialogModel dialogModel) { }

	private ValueTuple<Boolean, Boolean> GetDitheringEnabled() { }

	private ValueTuple<Boolean, Boolean> GetDitheringEnabled(SkinCenterTab tab) { }

	public override void Update() { }

	private void UpdateModel(bool force) { }

}

