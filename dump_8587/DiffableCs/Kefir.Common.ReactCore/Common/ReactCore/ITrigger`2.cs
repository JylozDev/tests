namespace Common.ReactCore;

public interface ITrigger
{

	public event Action<T1, T2> OnCall
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCall(Action<T1, T2> value) { }

	[CompilerGenerated]
	public void remove_OnCall(Action<T1, T2> value) { }

}

