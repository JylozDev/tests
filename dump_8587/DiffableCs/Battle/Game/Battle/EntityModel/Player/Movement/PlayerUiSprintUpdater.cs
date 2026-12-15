namespace Game.Battle.EntityModel.Player.Movement;

public class PlayerUiSprintUpdater : IUpdater
{
	private readonly TouchUiView _view; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private bool _isSprinting; //Field offset: 0x20

	public PlayerUiSprintUpdater(TouchUiView view, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

