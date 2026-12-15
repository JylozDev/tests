namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterCharactersVisibleModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly CharacterTemporaryModel _character; //Field offset: 0x20

	public SkinCenterCharactersVisibleModelUpdater(SkinCenterDialogModel dialogModel) { }

	private bool IsCharacterVisible(SkinCenterTab tab) { }

	public override void Update() { }

}

