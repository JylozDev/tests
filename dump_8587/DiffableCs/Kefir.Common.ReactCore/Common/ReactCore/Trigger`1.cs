namespace Common.ReactCore;

public class Trigger : ITrigger<T>, ICallTrigger<T>
{
	[CompilerGenerated]
	private Action<T> OnCall; //Field offset: 0x0

	public override event Action<T> OnCall
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public Trigger`1() { }

	[CompilerGenerated]
	public override void add_OnCall(Action<T> value) { }

	public override void Call(T value) { }

	[CompilerGenerated]
	public override void remove_OnCall(Action<T> value) { }

}

