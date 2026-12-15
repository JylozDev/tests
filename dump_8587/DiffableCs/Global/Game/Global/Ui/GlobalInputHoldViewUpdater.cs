namespace Game.Global.UI;

public class GlobalInputHoldViewUpdater : IUpdater
{
	private readonly GlobalInputHoldModel _model; //Field offset: 0x10
	private readonly GlobalInputHoldView _view; //Field offset: 0x18

	public GlobalInputHoldViewUpdater(GlobalInputHoldModel model, GlobalInputHoldView view) { }

	public override void Update() { }

}

