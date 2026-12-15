namespace Game.Global.Reputation;

public class ReputationItemInfoUpdater : IUpdater
{
	private readonly ReputationDialogView _view; //Field offset: 0x10
	private readonly ReputationViewModel _viewModel; //Field offset: 0x18
	private readonly CustomizerViewDescription _customizer; //Field offset: 0x20
	private readonly WeaponSkinViewDescriptions _weapons; //Field offset: 0x28
	private readonly EmotionViewDescriptions _emotions; //Field offset: 0x30
	private readonly CarSkinViewDescriptions _cars; //Field offset: 0x38
	private readonly HelicopterSkinViewDescriptions _helicopters; //Field offset: 0x40
	private readonly TattooUnlockInfoViewDescriptions _tattoos; //Field offset: 0x48
	private ImprisonmentAwardItemDescription _awardItemDescription; //Field offset: 0x50
	private readonly TattooViewDescriptions _tattooDescriptions; //Field offset: 0x58

	public ReputationItemInfoUpdater(ReputationDialogView view, ReputationViewModel viewModel, GlobalScreenContent content) { }

	private void ApplyTattoo() { }

	private ValueTuple<RarityItem, LocalizedString> GetItemInfo(ImprisonmentAwardItemDescription current) { }

	public override void Update() { }

}

