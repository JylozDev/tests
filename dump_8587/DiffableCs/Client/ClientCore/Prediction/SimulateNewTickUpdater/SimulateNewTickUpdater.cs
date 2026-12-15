namespace ClientCore.Prediction.SimulateNewTickUpdater;

public class SimulateNewTickUpdater : ISimulateNewTickUpdater
{
	private readonly PredictionSimulationModel _simulationModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x20

	public SimulateNewTickUpdater(PredictionSimulationModel simulationModel, TimeModel time, LastSimulatedTickModel lastSimulatedTickModel) { }

	public override void Update() { }

}

