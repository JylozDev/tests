namespace Game.Global.Reputation;

public class ReputationImprisonmentAwardViewUpdater : IUpdater
{
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x10
	private readonly ReputationDialogView _view; //Field offset: 0x18
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x20
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly IComponentInstantiateContent<ReputationRewardView> _itemViewTemplate; //Field offset: 0x38
	private readonly IComponentInstantiateContent<ReputationRewardView> _finalItemViewTemplate; //Field offset: 0x40
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x48
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x50
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x58
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x60
	private readonly ReadOnlyEnum<ImprisonmentAwardSetDescription> _imprisonmentAwardSetDescriptions; //Field offset: 0x68
	private ReputationRewardView _activeRewardView; //Field offset: 0x70
	private int _lastIndex; //Field offset: 0x78
	private CharacterSexDescription _lastCharacterSex; //Field offset: 0x80

	public ReputationImprisonmentAwardViewUpdater(ReputationDialogModel dialogModel, GlobalModel globalModel, ReputationViewModel reputationViewModel, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel imprisonmentYears, ReputationDialogView view, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<ReputationRewardView> itemViewTemplate, IComponentInstantiateContent<ReputationRewardView> finalItemViewTemplate, IRegisterDisposable registerDisposable) { }

	private static int CountItemsList(IReadOnlyList<ImprisonmentAwardItemDescription> itemsList, CharacterSexDescription sexDescription) { }

	private void Dispose() { }

	private static float GetImprisonmentYearsProgress(int currentImprisonmentYears, int characterYears, int sectionsYears, int partIndex, int partAmount) { }

	private void Initialize(int index, ImprisonmentAwardItemDescription itemDescription) { }

	private bool TryCreateReputationRewardView(ImprisonmentAwardItemDescription description, Transform container, int sectionsYears, int currentImprisonmentYears, int partIndex, int partAmount, TattooDescription tattooDescription, bool isFirst, bool isFinal) { }

	public override void Update() { }

	private void UpdateAwardSet() { }

	private void UpdateOwner() { }

	private void UpdateSelectItem() { }

}

