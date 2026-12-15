namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockViewUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public DefenseBlockViewUpdater(DefenseBlockModel defenseBlockModel, DefenseBlockPublicModel defenseBlock, IDefenseBlockView view, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, ITargetProvider targetProvider, ITargetObject targetObject) { }

	public override void Update() { }

}

