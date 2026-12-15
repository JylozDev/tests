namespace Common.ReactCore;

public class Trigger : ITrigger, ICallTrigger
{
	[CompilerGenerated]
	private Action OnCall; //Field offset: 0x10

	public override event Action OnCall
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 214
	}

	public Trigger() { }

	[CompilerGenerated]
	public override void add_OnCall(Action value) { }

	public override void Call() { }

	[CompilerGenerated]
	public override void remove_OnCall(Action value) { }

}

