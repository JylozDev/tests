namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockAccessUpdater : IUpdater
{
	private readonly DefenseBlockModel _defenseBlockModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18

	public DefenseBlockAccessUpdater(DefenseBlockModel defenseBlockModel, BattleModel battleModel) { }

	public override void Update() { }

}

