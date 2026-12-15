namespace Game.Battle.Prison;

public class PrisonLocationObjectsUpdater : IUpdater
{
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x10
	private readonly IUpdater _updaters; //Field offset: 0x18

	public PrisonLocationObjectsUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, NetworkStatusModel networkStatusModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, ReputationNewAwardModel reputationNewAwardModel, IRegisterDisposable registerDisposable) { }

	private void RegisterPrisonEscapeView(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, PrisonEscapeView view, LocationPrisonEscapeDescription prisonEscapeDescription, ITargetSubsystem targetSubsystem, LocalizationKeys localizationKeys, IRegisterDisposable registerDisposable) { }

	private void RegisterTattooUnlockView(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, TattooMasterView view, LocationTattooUnlockDescription tattooUnlockDescription, ITargetSubsystem targetSubsystem, LocalizationKeys localizationKeys, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

