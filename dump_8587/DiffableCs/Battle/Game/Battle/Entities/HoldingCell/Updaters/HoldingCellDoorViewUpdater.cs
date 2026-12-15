namespace Game.Battle.Entities.HoldingCell.Updaters;

public class HoldingCellDoorViewUpdater : IStoppedUpdater
{
	private readonly HoldingCellModel _model; //Field offset: 0x10
	private readonly HoldingCellView _view; //Field offset: 0x18
	private long _lastReleaseTs; //Field offset: 0x20
	private bool _inOpenAnimation; //Field offset: 0x28

	internal HoldingCellDoorViewUpdater(HoldingCellEntityModel entityModel, HoldingCellView view) { }

	public override void Stop() { }

	public override void Update() { }

}

