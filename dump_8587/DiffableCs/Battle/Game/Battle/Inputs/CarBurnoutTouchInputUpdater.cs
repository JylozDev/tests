namespace Game.Battle.Inputs;

public class CarBurnoutTouchInputUpdater : IUpdater
{
	private readonly CarControlView _carControlView; //Field offset: 0x10
	private readonly InputModel _carBurnoutInputModel; //Field offset: 0x18

	public CarBurnoutTouchInputUpdater(CarControlView carControlView, InputModel carBurnoutInputModel) { }

	public override void Update() { }

}

