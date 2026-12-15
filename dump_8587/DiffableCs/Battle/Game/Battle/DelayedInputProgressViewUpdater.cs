namespace Game.Battle;

public class DelayedInputProgressViewUpdater : IUpdater
{
	private readonly DelayedInputActionModel _delayedInputActionModel; //Field offset: 0x10
	private readonly GlobalInputHoldModel _globalInputHold; //Field offset: 0x18
	private bool _hasProgress; //Field offset: 0x20

	public DelayedInputProgressViewUpdater(DelayedInputActionModel delayedInputActionModel, GlobalInputHoldModel globalInputHold) { }

	public override void Update() { }

}

