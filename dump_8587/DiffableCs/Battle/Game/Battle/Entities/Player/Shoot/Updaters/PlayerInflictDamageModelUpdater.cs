namespace Game.Battle.Entities.Player.Shoot.Updaters;

public class PlayerInflictDamageModelUpdater : IUpdater
{
	private readonly DamageModel _damageModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private long _lastIndex; //Field offset: 0x20

	public PlayerInflictDamageModelUpdater(DamageModel damageModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

