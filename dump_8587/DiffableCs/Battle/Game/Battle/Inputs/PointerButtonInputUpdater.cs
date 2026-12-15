namespace Game.Battle.Inputs;

public class PointerButtonInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly PointerButtonView _button; //Field offset: 0x18
	private readonly PointerTriggerMode _triggerMode; //Field offset: 0x20

	public PointerButtonInputUpdater(InputModel inputModel, PointerButtonView button, PointerTriggerMode triggerMode = 1) { }

	private bool ConsumeClicked() { }

	public override void Update() { }

}

