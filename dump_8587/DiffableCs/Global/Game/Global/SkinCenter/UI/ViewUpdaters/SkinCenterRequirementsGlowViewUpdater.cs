namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class SkinCenterRequirementsGlowViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly SkinCenterDialogRequirementsView _view; //Field offset: 0x20
	private SkinCenterTab _lastTab; //Field offset: 0x28
	private string _currentId; //Field offset: 0x30
	private bool _wasRequirement; //Field offset: 0x38

	public SkinCenterRequirementsGlowViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, SkinCenterDialogRequirementsView view) { }

	private string GetCurrentId() { }

	public override void Update() { }

}

