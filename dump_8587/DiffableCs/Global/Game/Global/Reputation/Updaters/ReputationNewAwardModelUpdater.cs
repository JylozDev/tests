namespace Game.Global.Reputation.Updaters;

public class ReputationNewAwardModelUpdater : IUpdater
{
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x10
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x18
	private readonly Func<SkinCenterModel> _skinCenterModelProvider; //Field offset: 0x20
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x28
	private readonly ReputationNewAwardModel _newAwardModel; //Field offset: 0x30
	private int _lastImprisonmentYears; //Field offset: 0x38
	private bool _wasReputationDialogVisible; //Field offset: 0x3C
	private CharacterSexDescription _lastSex; //Field offset: 0x40

	public ReputationNewAwardModelUpdater(IImprisonmentYearsReadonlyModel imprisonmentYears, ReputationDialogModel reputationDialogModel, Func<SkinCenterModel> skinCenterModelProvider, PlayerPrefsModel playerPrefsModel, ReputationNewAwardModel newAwardModel) { }

	private void Recompute(CharacterSexDescription sex) { }

	public override void Update() { }

}

