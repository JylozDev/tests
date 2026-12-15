namespace Game.Battle.EntityModel.Car;

public class CarPositionViewUpdater : IUpdater
{
	private readonly CarClientModel _model; //Field offset: 0x10
	private readonly CarEntityView _view; //Field offset: 0x18

	public CarPositionViewUpdater(CarClientModel model, CarEntityView view) { }

	public override void Update() { }

}

