namespace Game.Global.UI.SkinCenter;

public class SkinCenterCharacterCustomizationModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly TattoosModel _tattoosModel; //Field offset: 0x20
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x28
	private readonly HashSet<CharacterTabDescription> _visibleMaskTabs; //Field offset: 0x30

	public SkinCenterCharacterCustomizationModelUpdater(SkinCenterDialogModel dialogModel, TattoosModel tattoosModel, ICustomizationModel customizationModel) { }

	private bool HasPreviewMask() { }

	public override void Update() { }

	private void UpdateBag() { }

	private void UpdateMask() { }

	private void UpdateTattoo(TattooDescription tattooDescription, CharacterCustomizationModel characterCustomizationModel) { }

}

