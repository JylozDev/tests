namespace Game.Global.UI.SkinCenter;

public class TouchSkinCenterColorToggleInputUpdater : IUpdater
{
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly ClickButtonView _buttonView; //Field offset: 0x20

	public TouchSkinCenterColorToggleInputUpdater(GlobalUISoundModel soundModel, SkinCenterDialogModel dialogModel, ClickButtonView buttonView) { }

	public override void Update() { }

}

