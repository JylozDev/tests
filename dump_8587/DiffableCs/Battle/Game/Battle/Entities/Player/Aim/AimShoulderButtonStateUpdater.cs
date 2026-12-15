namespace Game.Battle.Entities.Player.Aim;

public class AimShoulderButtonStateUpdater : IUpdater
{
	private readonly StateGroup _stateGroup; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private Nullable<Boolean> _isLeftShoulder; //Field offset: 0x20

	public AimShoulderButtonStateUpdater(StateGroup stateGroup, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

