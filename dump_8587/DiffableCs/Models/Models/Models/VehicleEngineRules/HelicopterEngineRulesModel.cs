namespace Models.Models.VehicleEngineRules;

public class HelicopterEngineRulesModel : VehicleEngineRulesModel
{
	private readonly VehicleTransformTickDataModel _transformTickData; //Field offset: 0x18

	public HelicopterEngineRulesModel(VehicleSeatsModel seats, VehicleTransformTickDataModel transformTickData) { }

	protected virtual bool IsEngineShouldBeActiveBySpecialRules() { }

}

