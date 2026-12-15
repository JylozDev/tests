namespace Models.Systems;

public class PredictVehicleLeaveSystem : System<VehicleLeaveModel>
{
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x38

	public PredictVehicleLeaveSystem(PredictionExtraTimeModel predictionExtraTimeModel) { }

	protected virtual void Tick(ITick tick) { }

}

