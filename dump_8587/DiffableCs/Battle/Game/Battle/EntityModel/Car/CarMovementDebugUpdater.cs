namespace Game.Battle.EntityModel.Car;

public class CarMovementDebugUpdater : IUpdater
{
	private readonly CarClientModel _carClientModel; //Field offset: 0x10
	private readonly CarModel _serverModel; //Field offset: 0x18
	private readonly bool _enabled; //Field offset: 0x20
	private long _lastExtrapolationBaseSnapshotTickIndex; //Field offset: 0x28
	private long _lastExtrapolationTickIndex; //Field offset: 0x30

	public CarMovementDebugUpdater(CarClientModel carClientModel, CarModel serverModel, bool enabled) { }

	public override void Update() { }

}

