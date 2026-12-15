namespace Game.Battle.Entities.Player.Updaters;

public class PlayerHasActualDataUpdater : IUpdater
{
	private const long _ticksGap = 10; //Field offset: 0x0
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly PlayerClientModel _playerClientModel; //Field offset: 0x20

	public PlayerHasActualDataUpdater(BattleModel battleModel, IDataTickModel dataTickModel, PlayerClientModel playerClientModel) { }

	public override void Update() { }

}

