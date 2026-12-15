namespace Game.Battle.Inputs;

public class InputModel
{
	internal enum InputMode : int
	{
		Holding = 0,
		Press = 1,
		PressAndHolding = 2,
	}

	private bool _isTriggered; //Field offset: 0x10
	private int _frameCount; //Field offset: 0x14
	[CompilerGenerated]
	private InputMode <Mode>k__BackingField; //Field offset: 0x18

	public bool IsTriggered
	{
		 get { } //Length: 66
		 set { } //Length: 58
	}

	public InputMode Mode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool WasTriggeredLastFrame
	{
		 get { } //Length: 29
	}

	public InputModel() { }

	public bool get_IsTriggered() { }

	[CompilerGenerated]
	public InputMode get_Mode() { }

	public bool get_WasTriggeredLastFrame() { }

	public void set_IsTriggered(bool value) { }

	[CompilerGenerated]
	public void set_Mode(InputMode value) { }

}

