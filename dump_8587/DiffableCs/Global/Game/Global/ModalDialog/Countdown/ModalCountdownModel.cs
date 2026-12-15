namespace Game.Global.ModalDialog.Countdown;

public class ModalCountdownModel
{
	[CompilerGenerated]
	private bool <IsModelActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <TimeLeft>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ModalCountdownState <State>k__BackingField; //Field offset: 0x20

	public private bool IsModelActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ModalCountdownState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private long TimeLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public ModalCountdownModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_IsModelActive() { }

	[CompilerGenerated]
	public ModalCountdownState get_State() { }

	[CompilerGenerated]
	public long get_TimeLeft() { }

	public void Set(long timeLeft, ModalCountdownState state) { }

	[CompilerGenerated]
	private void set_IsModelActive(bool value) { }

	[CompilerGenerated]
	private void set_State(ModalCountdownState value) { }

	[CompilerGenerated]
	private void set_TimeLeft(long value) { }

	public void SetState(ModalCountdownState state) { }

	public void SetTimeLeft(long timeLeft) { }

}

