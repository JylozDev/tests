namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterRotorRotationViewUpdater : IUpdater
{
	private readonly HelicopterRotorClientModel _rotorClientModel; //Field offset: 0x10
	private readonly HelicopterRotorView _view; //Field offset: 0x18

	public HelicopterRotorRotationViewUpdater(HelicopterRotorClientModel rotorClientModel, HelicopterRotorView view) { }

	public override void Update() { }

}

