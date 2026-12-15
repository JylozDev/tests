namespace Game.Battle.Player;

public class SqrDistanceUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18

	public SqrDistanceUpdater(BattleModel battleModel) { }

	private float SqrDistance(float x1, float y1, float z1, float x2, float y2, float z2) { }

	public override void Update() { }

}

