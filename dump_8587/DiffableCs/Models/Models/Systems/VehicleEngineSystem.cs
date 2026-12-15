namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"engine", "engineRules", "engineTickData", "isPartialPrediction"})]
public class VehicleEngineSystem : System<ValueTuple`4<VehicleEngineModel, VehicleEngineRulesModel, VehicleEngineTickDataModel, Boolean>>
{

	public VehicleEngineSystem() { }

	protected virtual void Tick(ITick tick) { }

}

