namespace Game.Battle.Entities.Car;

public class CarSoakingEnableUpdater : LODUpdater
{
	private readonly CarSoakingModel _carSoakingModel; //Field offset: 0x18
	private readonly CarSoakingView _carSoakingView; //Field offset: 0x20

	public CarSoakingEnableUpdater(CarSoakingModel carSoakingModel, CarSoakingView carSoakingView) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

