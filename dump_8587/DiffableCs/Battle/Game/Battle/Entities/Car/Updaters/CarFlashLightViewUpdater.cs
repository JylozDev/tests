namespace Game.Battle.Entities.Car.Updaters;

public class CarFlashLightViewUpdater : IUpdater
{
	private readonly CarHeadlightsView _view; //Field offset: 0x10
	private readonly CarSirenModel _sirenModel; //Field offset: 0x18
	private bool _isStarted; //Field offset: 0x20

	public CarFlashLightViewUpdater(CarHeadlightsView view, CarSirenModel sirenModel) { }

	public override void Update() { }

}

