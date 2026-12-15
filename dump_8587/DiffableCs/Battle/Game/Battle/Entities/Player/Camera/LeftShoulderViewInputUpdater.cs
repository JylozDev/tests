namespace Game.Battle.Entities.Player.Camera;

public class LeftShoulderViewInputUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly InputModel _leftShoulderViewInputModel; //Field offset: 0x20

	public LeftShoulderViewInputUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputModel leftShoulderViewInputModel) { }

	public override void Update() { }

}

