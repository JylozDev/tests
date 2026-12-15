namespace Game.Battle.EntityModel.Player.Weapon;

public class PlayerAimModeUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly InputModel _aimModeInputModel; //Field offset: 0x20

	public PlayerAimModeUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel aimModeInputModel) { }

	public override void Update() { }

}

