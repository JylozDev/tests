namespace Game.Battle.Entities.Car.Updaters;

public class CarSpoilerViewUpdate : IUpdater
{
	private readonly TweenAnimation _tween; //Field offset: 0x10
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x18
	private bool _wasSpoilerActive; //Field offset: 0x20
	private readonly CarEntityModel _carEntityModel; //Field offset: 0x28

	public CarSpoilerViewUpdate(CarEntityModel carEntityModel, TweenAnimation tween, CarViewDescriptions carViewDescriptions) { }

	private float GetCarSpeed() { }

	public override void Update() { }

}

