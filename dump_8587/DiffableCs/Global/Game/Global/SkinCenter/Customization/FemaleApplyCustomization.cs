namespace Game.Global.SkinCenter.Customization;

public class FemaleApplyCustomization : IApplyCustomization, IDisposable
{
	private readonly CharacterCustomizationViewModel _characterCustomizationViewModel; //Field offset: 0x10
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x18
	private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> _loadingModel; //Field offset: 0x20
	private readonly CustomizationColorModel _customizationColorModel; //Field offset: 0x28

	public FemaleApplyCustomization(CharacterCustomizationViewModel characterCustomizationViewModel, CharacterCustomizationView customizationView, SkinLoadingModel<CustomizationFemaleSnapshotModel> loadingModel, CustomizerViewDescription customizerViewDescription) { }

	public override void Apply() { }

	public override void Dispose() { }

	private static void UpdateCharacterViewModel(CharacterCustomizationViewModel viewModel, CustomizationFemaleSnapshotModel snapshot) { }

	private static void UpdateColorModel(CustomizationColorModel colorModel, CustomizationFemaleSnapshotModel snapshot) { }

}

