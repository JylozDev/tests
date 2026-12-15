namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class KeyboardSkinCenterHintViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly HoldPointerButtonView _backHintView; //Field offset: 0x18
	private readonly SkinCenterLocalization _skinCenterLocalization; //Field offset: 0x20
	private bool _isBack; //Field offset: 0x28

	public KeyboardSkinCenterHintViewUpdater(SkinCenterDialogModel dialogModel, HoldPointerButtonView backHintView, SkinCenterLocalization skinCenterLocalization) { }

	public override void Update() { }

}

