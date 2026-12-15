namespace Game.Battle.Observer;

public class BattleObserverLookInputUpdater : IUpdater
{
	private readonly ObserverInputModel _observerModel; //Field offset: 0x10
	private readonly InputAction _lookAction; //Field offset: 0x18
	private Vector3 _orientation; //Field offset: 0x20
	private Vector3 _orientationLerp; //Field offset: 0x2C

	public BattleObserverLookInputUpdater(ObserverActions actions, ObserverInputModel observerModel) { }

	public override void Update() { }

}

