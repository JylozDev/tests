namespace Game.Battle.Inputs;

public class CarHandBrakeInputUpdater : IUpdater
{
	private readonly InputModel _carHandBrakeInputModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18

	public CarHandBrakeInputUpdater(InputModel carHandBrakeInputModel, BattleInputModel battleInputModel) { }

	public override void Update() { }

}

