namespace Game.Battle.Inputs;

public class DropCargoInputUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InputModel _inputModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20

	public DropCargoInputUpdater(BattleModel battleModel) { }

	public override void Update() { }

}

