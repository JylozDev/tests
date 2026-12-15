namespace Game.Battle;

public class BattleLoadingUpdater : IUpdater
{
	private readonly LoadingModel _loadingModel; //Field offset: 0x10
	private readonly StartGameModel _startGameModel; //Field offset: 0x18
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly IUpdater _roleTipLoadedContentUpdater; //Field offset: 0x30
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x38
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x40
	private bool _initialized; //Field offset: 0x48
	private bool _wasLoadedRoleTips; //Field offset: 0x49

	public BattleLoadingUpdater(GlobalModel globalModel, StartGameModel startGameModel, ScopesLoadingModel scopesLoadingModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent content) { }

	private bool CheckVehicleIsLoadedIfPlayerIsInTheVehicle(PlayerEntityModel player) { }

	private bool IsPlayerCustomizationLoaded(PlayerEntityModel player) { }

	private bool IsScopesLoading() { }

	public override void Update() { }

}

