namespace Common.ReactCore;

public class Trigger : ITrigger<T1, T2, T3>, ICallTrigger<T1, T2, T3>
{
	[CompilerGenerated]
	private Action<T1, T2, T3> OnCall; //Field offset: 0x0

	public override event Action<T1, T2, T3> OnCall
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public Trigger`3() { }

	[CompilerGenerated]
	public override void add_OnCall(Action<T1, T2, T3> value) { }

	public override void Call(T1 value1, T2 value2, T3 value3) { }

	[CompilerGenerated]
	public override void remove_OnCall(Action<T1, T2, T3> value) { }

}

