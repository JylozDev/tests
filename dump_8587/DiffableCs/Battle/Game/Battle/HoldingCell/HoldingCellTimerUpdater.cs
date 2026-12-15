namespace Game.Battle.HoldingCell;

public class HoldingCellTimerUpdater : IUpdater
{
	private readonly HoldingCellTimerView _view; //Field offset: 0x10
	private readonly BattleCharacterHoldingCellModel _battleCharacterHoldingCellModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _isDetained; //Field offset: 0x28

	public HoldingCellTimerUpdater(HoldingCellTimerView view, BattleCharacterHoldingCellModel battleCharacterHoldingCellModel, INow now) { }

	public override void Update() { }

}

