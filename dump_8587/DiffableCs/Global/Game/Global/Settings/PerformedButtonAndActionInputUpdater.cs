namespace Game.Global.Settings;

public class PerformedButtonAndActionInputUpdater : IUpdater
{
	private readonly Action _action; //Field offset: 0x10
	private readonly HoldPointerButtonView _pointerButtonView; //Field offset: 0x18
	private readonly InputAction _closeAction; //Field offset: 0x20

	public PerformedButtonAndActionInputUpdater(Action action, HoldPointerButtonView pointerButtonView, InputAction closeAction) { }

	public override void Update() { }

}

