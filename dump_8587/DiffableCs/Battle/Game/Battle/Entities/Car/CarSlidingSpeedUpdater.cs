namespace Game.Battle.Entities.Car;

public class CarSlidingSpeedUpdater : IUpdater
{
	private readonly CarClientModel _car; //Field offset: 0x10
	private readonly VehiclePhysicsDataModel _physicsDataModel; //Field offset: 0x18
	private readonly Single[] _slidingSpeed; //Field offset: 0x20

	public CarSlidingSpeedUpdater(CarClientModel car) { }

	private float FillSpeed() { }

	private float ShiftSpeed() { }

	public override void Update() { }

}

