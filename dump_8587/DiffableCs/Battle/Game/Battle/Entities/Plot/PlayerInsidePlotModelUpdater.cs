namespace Game.Battle.Entities.Plot;

public class PlayerInsidePlotModelUpdater : IUpdater
{
	private readonly PlayerInsidePlotModel _playerInsidePlotModel; //Field offset: 0x10
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20

	public PlayerInsidePlotModelUpdater(PlayerInsidePlotModel playerInsidePlotModel, BattleCharacterModel characterModel, BattleModel battleModel) { }

	public override void Update() { }

}

