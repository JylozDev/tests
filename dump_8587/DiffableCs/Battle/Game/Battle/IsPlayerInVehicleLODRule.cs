namespace Game.Battle;

public class IsPlayerInVehicleLODRule : LODRule
{
	private readonly CarClientModel _carModel; //Field offset: 0x10
	private readonly bool _isInVehicle; //Field offset: 0x18
	private readonly DistanceLODRule _distanceLODRule; //Field offset: 0x20

	public IsPlayerInVehicleLODRule(CarClientModel carModel, bool isInVehicle, DistanceLODRule distanceLODRule) { }

	public virtual bool CanUpdate() { }

}

