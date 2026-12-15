namespace Game.Battle.Entities.Player.Updaters;

public class BollardActiveUpdater : IUpdater
{
	private readonly BollardActiveModel _bollardActiveModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly CopsRoleData _copsRoleData; //Field offset: 0x20

	public BollardActiveUpdater(BollardActiveModel bollardActiveModel, IBattleEntitiesModel battleEntitiesModel, CopsRoleData copsRoleData) { }

	public override void Update() { }

}

