namespace Game.Battle.EntityModel.Player.Debug;

public class DebugDataUpdater : IUpdater
{
	private readonly IDataModel _dataModel; //Field offset: 0x10
	private long _dataTickIndex; //Field offset: 0x18

	public DebugDataUpdater(IDataModel dataModel) { }

	public override void Update() { }

}

