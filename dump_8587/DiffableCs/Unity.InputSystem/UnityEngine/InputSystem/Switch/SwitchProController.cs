namespace UnityEngine.InputSystem.Switch;

public abstract class SwitchProController : Gamepad
{

	public ButtonControl aButton
	{
		 get { } //Length: 8
	}

	public ButtonControl bButton
	{
		 get { } //Length: 8
	}

	public ButtonControl xButton
	{
		 get { } //Length: 8
	}

	public ButtonControl yButton
	{
		 get { } //Length: 8
	}

	protected SwitchProController() { }

	public ButtonControl get_aButton() { }

	public ButtonControl get_bButton() { }

	public ButtonControl get_xButton() { }

	public ButtonControl get_yButton() { }

}

