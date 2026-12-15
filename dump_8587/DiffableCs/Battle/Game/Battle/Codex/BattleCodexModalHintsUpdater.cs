namespace Game.Battle.Codex;

public class BattleCodexModalHintsUpdater : IUpdater
{
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x10
	private readonly IUpdater _hintUpdater; //Field offset: 0x18
	private readonly IUpdater _closeUpdater; //Field offset: 0x20

	public BattleCodexModalHintsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, IBattleEntitiesModel battleEntitiesModel, IRoomConnection connection, InputActions inputActions) { }

	public override void Update() { }

}

