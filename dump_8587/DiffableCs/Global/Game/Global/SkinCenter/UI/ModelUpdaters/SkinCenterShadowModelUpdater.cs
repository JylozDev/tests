namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterShadowModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly ShadowModel _shadowModel; //Field offset: 0x20
	private SkinCenterTab _lastTab; //Field offset: 0x28
	private CharacterSexDescription _lastSex; //Field offset: 0x30
	private string _lastPreviewItemId; //Field offset: 0x38

	public SkinCenterShadowModelUpdater(SkinCenterDialogModel dialogModel) { }

	private ValueTuple<Boolean, Boolean> GetShadowEnabled() { }

	private ValueTuple<Boolean, Boolean> GetShadowEnabled(SkinCenterTab tab) { }

	public override void Update() { }

}

