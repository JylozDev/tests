namespace Game.Battle.UiUpdater;

public class BattleCameraUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BattleCameraUpdater(CinemachineBrain cameraBrain, BattleModel battleModel, BattleScreenView battleScreenView, Volume[] volumes, DepthOfField depthOfField, GlobalModel globalModel, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

