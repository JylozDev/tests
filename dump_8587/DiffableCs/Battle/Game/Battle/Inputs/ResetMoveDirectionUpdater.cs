namespace Game.Battle.Inputs;

public class ResetMoveDirectionUpdater : IUpdater
{
	private readonly PlayerMovementInputModel _playerMovementInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x20

	public ResetMoveDirectionUpdater(PlayerMovementInputModel playerMovementInput, IBattleEntitiesModel battleEntitiesModel, InputHandlersManager inputHandlersManager) { }

	public override void Update() { }

}

