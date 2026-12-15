namespace ClientCore.Prediction.SimulatePreviousTicksUpdater;

public class SimulatePreviousTicksUpdater : ISimulatePreviousTicksUpdater
{
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x10
	private readonly PredictionSimulationModel _simulationModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x28

	public SimulatePreviousTicksUpdater(IDataTickModel dataTickModel, PredictionSimulationModel simulationModel, TimeModel time, LastSimulatedTickModel lastSimulatedTickModel) { }

	public override void Update() { }

}

