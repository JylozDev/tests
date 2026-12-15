namespace Game.Battle.Prison;

public class PrisonAccusationInfoDialogUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly PrisonAccusationDialogModel _dialogModel; //Field offset: 0x28
	private readonly PrisonAccusationDocumentView _dialogView; //Field offset: 0x30
	private readonly PrisonImprisonmentView _imprisonmentView; //Field offset: 0x38
	private int _dailyEarnedYears; //Field offset: 0x40
	private readonly int _debtBonusYears; //Field offset: 0x44
	private readonly bool _hasDebtBonus; //Field offset: 0x48

	public PrisonAccusationInfoDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView) { }

	private void DefineDialogView() { }

	private static Text<Int32> GetTermLimitHint(PrisonLocalization localization, int sessionYears, int bonusYears, int realmEarnedYears, int currentYears) { }

	public override void Update() { }

	private void UpdateTerm(int dailyEarnedYears) { }

}

