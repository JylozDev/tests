namespace Game.Battle.UiUpdater;

public class UiRoleUpdater : IUpdater
{
	private readonly StateElementBase _state; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private PlayerRole _role; //Field offset: 0x20

	public UiRoleUpdater(StateElementBase state, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

