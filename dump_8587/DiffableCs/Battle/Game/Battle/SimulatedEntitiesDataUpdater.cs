namespace Game.Battle;

public class SimulatedEntitiesDataUpdater : IUpdater
{
	private readonly Dictionary<Int32, IData> _simulatedModels; //Field offset: 0x10
	private readonly IDataUpdatesModel _dataUpdatesModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private long _dataTickIndex; //Field offset: 0x28

	public SimulatedEntitiesDataUpdater(Dictionary<Int32, IData> simulatedModels, IDataUpdatesModel dataUpdatesModel, TimeModel time) { }

	public override void Update() { }

}

