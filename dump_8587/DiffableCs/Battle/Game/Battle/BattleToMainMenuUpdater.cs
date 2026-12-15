namespace Game.Battle;

public class BattleToMainMenuUpdater : IUpdater
{
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public BattleToMainMenuUpdater(NetworkStatusModel networkStatusModel, IBattleEntitiesModel battleEntitiesModel, INow now) { }

	public override void Update() { }

}

