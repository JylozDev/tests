namespace Game.Global.Checkbox;

public class CheckboxViewActionUpdater : IUpdater
{
	private readonly Action<Boolean> _action; //Field offset: 0x10
	private readonly ToggleStateView _toggleView; //Field offset: 0x18

	public CheckboxViewActionUpdater(Action<Boolean> action, ToggleStateView toggleView) { }

	public override void Update() { }

}

