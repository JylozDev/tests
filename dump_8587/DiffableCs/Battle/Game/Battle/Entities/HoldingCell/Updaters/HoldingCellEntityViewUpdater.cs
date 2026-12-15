namespace Game.Battle.Entities.HoldingCell.Updaters;

public class HoldingCellEntityViewUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _updater; //Field offset: 0x10

	public HoldingCellEntityViewUpdater(HoldingCellEntityModel entityModel, HoldingCellView view) { }

	public override void Stop() { }

	public override void Update() { }

}

