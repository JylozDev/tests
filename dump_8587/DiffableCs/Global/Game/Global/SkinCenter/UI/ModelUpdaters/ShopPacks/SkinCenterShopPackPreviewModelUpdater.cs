namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks;

public class SkinCenterShopPackPreviewModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private string _lastPreviewItemId; //Field offset: 0x20
	private CharacterSexDescription _lastPreviewSex; //Field offset: 0x28

	public SkinCenterShopPackPreviewModelUpdater(SkinCenterDialogModel dialogModel) { }

	public override void Update() { }

}

