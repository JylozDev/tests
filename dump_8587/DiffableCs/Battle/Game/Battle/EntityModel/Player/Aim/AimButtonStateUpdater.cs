namespace Game.Battle.EntityModel.Player.Aim;

public class AimButtonStateUpdater : IUpdater
{
	private readonly StateElementBase _aimButtonState; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private bool _isAiming; //Field offset: 0x20

	public AimButtonStateUpdater(StateElementBase aimButtonState, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

