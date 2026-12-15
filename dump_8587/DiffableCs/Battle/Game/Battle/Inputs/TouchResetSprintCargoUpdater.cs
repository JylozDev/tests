namespace Game.Battle.Inputs;

public class TouchResetSprintCargoUpdater : IUpdater
{
	private readonly InputModel _sprintInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public TouchResetSprintCargoUpdater(InputModel sprintInputModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

