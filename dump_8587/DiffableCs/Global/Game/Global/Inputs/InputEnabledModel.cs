namespace Game.Global.Inputs;

public class InputEnabledModel
{
	private readonly InputActionMap _actionMap; //Field offset: 0x10
	private int _disableCounter; //Field offset: 0x18

	public InputEnabledModel(InputActionMap actionMap) { }

	public void Disable() { }

	public void Enable() { }

	private void UpdateEnabled() { }

}

