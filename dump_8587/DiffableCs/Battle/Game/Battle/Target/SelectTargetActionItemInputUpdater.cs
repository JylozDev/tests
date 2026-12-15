namespace Game.Battle.Target;

public class SelectTargetActionItemInputUpdater : IUpdater
{
	private readonly TargetModel _targetModel; //Field offset: 0x10
	private readonly BattleActions _inputActions; //Field offset: 0x18

	public SelectTargetActionItemInputUpdater(TargetModel targetModel, BattleActions inputActions) { }

	public override void Update() { }

}

