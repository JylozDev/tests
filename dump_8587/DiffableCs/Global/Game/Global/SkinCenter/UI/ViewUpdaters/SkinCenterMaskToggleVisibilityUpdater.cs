namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class SkinCenterMaskToggleVisibilityUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly ToggleStateView _view; //Field offset: 0x18
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly GameObject _viewObject; //Field offset: 0x30
	private bool _isShowMaskEnabled; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x39

	public SkinCenterMaskToggleVisibilityUpdater(SkinCenterDialogModel dialogModel, ToggleStateView view, ICustomizationModel customizationModel, GlobalUISoundModel uiSoundModel) { }

	private override void Core.Updater.IUpdater.Update() { }

}

