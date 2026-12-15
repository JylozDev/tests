namespace Game.Global.SkinCenter.Customization;

public class MaleApplyCustomization : IApplyCustomization, IDisposable
{
	private readonly CharacterCustomizationViewModel _characterCustomizationViewModel; //Field offset: 0x10
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x18
	private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> _loadingModel; //Field offset: 0x20
	private readonly CustomizationColorModel _customizationColorModel; //Field offset: 0x28

	public MaleApplyCustomization(CharacterCustomizationViewModel characterCustomizationViewModel, CharacterCustomizationView customizationView, SkinLoadingModel<CustomizationMaleSnapshotModel> loadingModel, CustomizerViewDescription customizerViewDescription) { }

	public override void Apply() { }

	public override void Dispose() { }

	private static void UpdateCharacterViewModel(CharacterCustomizationViewModel viewModel, CustomizationMaleSnapshotModel snapshot) { }

	private static void UpdateColorModel(CustomizationColorModel colorModel, CustomizationMaleSnapshotModel snapshot) { }

}

