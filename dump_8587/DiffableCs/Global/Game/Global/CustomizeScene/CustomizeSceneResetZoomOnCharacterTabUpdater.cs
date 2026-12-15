namespace Game.Global.CustomizeScene;

public class CustomizeSceneResetZoomOnCharacterTabUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly SkinCenterCharacterZoomView _view; //Field offset: 0x20
	private CharacterTabDescription _wasTab; //Field offset: 0x28

	public CustomizeSceneResetZoomOnCharacterTabUpdater(SkinCenterDialogModel dialogModel, SkinCenterCharacterZoomView view) { }

	private static CharacterTabDescription GetTab(SkinCenterTab tab) { }

	public override void Update() { }

}

