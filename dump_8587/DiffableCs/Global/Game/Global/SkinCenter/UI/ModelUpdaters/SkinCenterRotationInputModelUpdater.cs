namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterRotationInputModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SceneRotationInputModel _swipeCharacterModel; //Field offset: 0x18

	public SkinCenterRotationInputModelUpdater(SkinCenterDialogModel dialogModel) { }

	public override void Update() { }

}

