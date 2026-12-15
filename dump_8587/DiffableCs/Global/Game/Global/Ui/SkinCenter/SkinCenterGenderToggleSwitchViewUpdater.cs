namespace Game.Global.UI.SkinCenter;

public class SkinCenterGenderToggleSwitchViewUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly SkinCenterGenderToggleSwitchView _view; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28
	private bool _isInited; //Field offset: 0x29

	public SkinCenterGenderToggleSwitchViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterGenderToggleSwitchView view) { }

	private bool GetIsActive() { }

	private CharacterSexDescription GetSex() { }

	private int GetState() { }

	private void SetStateNoAnim() { }

	public override void Update() { }

}

