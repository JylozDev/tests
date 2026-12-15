namespace Game.Global.Reputation;

public class ReputationCharacterCustomizationModelUpdater : IUpdater
{
	private readonly ReputationViewModel _viewModel; //Field offset: 0x10
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x18
	private readonly CharacterTemporaryModel _character; //Field offset: 0x20
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x28
	private ImprisonmentAwardItemDescription _awardItemDescription; //Field offset: 0x30
	private CharacterSexDescription _characterSex; //Field offset: 0x38
	private bool _isNaked; //Field offset: 0x40

	public ReputationCharacterCustomizationModelUpdater(ReputationViewModel viewModel, ReputationSceneModel reputationSceneModel, CustomizerViewDescription customizerViewDescription) { }

	private bool IsForceBald() { }

	public override void Update() { }

	private void UpdateBag(CharacterCustomizationModel customizationModel) { }

	private void UpdateBody(CharacterCustomizationModel customizationModel) { }

	private void UpdateKeychain(CharacterCustomizationModel customizationModel) { }

	private void UpdateMask(CharacterCustomizationModel customizationModel) { }

	private void UpdateTattoo(CharacterCustomizationModel customizationModel) { }

}

