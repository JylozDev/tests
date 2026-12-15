namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterRotorRotationUpdater : IUpdater
{
	private readonly HelicopterRotorClientModel _rotorClientModel; //Field offset: 0x10
	private readonly HelicopterEngineClientModel _engineClientModel; //Field offset: 0x18
	private readonly float _maxRotationSpeed; //Field offset: 0x20

	public HelicopterRotorRotationUpdater(HelicopterRotorClientModel rotorClientModel, HelicopterEngineClientModel engineClientModel, float maxRotationSpeed) { }

	public override void Update() { }

}

