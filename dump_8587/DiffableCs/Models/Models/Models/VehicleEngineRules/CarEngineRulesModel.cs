namespace Models.Models.VehicleEngineRules;

public class CarEngineRulesModel : VehicleEngineRulesModel
{

	public CarEngineRulesModel(VehicleSeatsModel seats) { }

	protected virtual bool IsEngineShouldBeActiveBySpecialRules() { }

}

