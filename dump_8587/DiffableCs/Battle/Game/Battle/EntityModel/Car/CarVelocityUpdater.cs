namespace Game.Battle.EntityModel.Car;

public class CarVelocityUpdater : IUpdater
{
	private readonly CarClientModel _clientModel; //Field offset: 0x10
	private readonly int _tickPeriod; //Field offset: 0x18
	private readonly SetMovementModel _position; //Field offset: 0x20
	private readonly TimelineTimeOffsetModel _timeOffset; //Field offset: 0x28

	public CarVelocityUpdater(CarClientModel clientModel, TimeModel time) { }

	public override void Update() { }

}

