namespace Game.Battle.EntityModel.Roulette;

public class RouletteViewUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public RouletteViewUpdater(RouletteEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, ITargetSubsystem targetSubsystem, RegisterDisposable registerDisposable) { }

	public override void Update() { }

}

