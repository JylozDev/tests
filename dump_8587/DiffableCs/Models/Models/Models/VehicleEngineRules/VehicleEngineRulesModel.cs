namespace Models.Models.VehicleEngineRules;

public abstract class VehicleEngineRulesModel
{
	private readonly VehicleSeatsModel _seats; //Field offset: 0x10

	protected VehicleEngineRulesModel(VehicleSeatsModel seats) { }

	public bool IsEngineShouldBeActive() { }

	protected abstract bool IsEngineShouldBeActiveBySpecialRules() { }

}

