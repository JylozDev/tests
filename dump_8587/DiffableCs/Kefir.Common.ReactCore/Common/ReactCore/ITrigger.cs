namespace Common.ReactCore;

public interface ITrigger
{

	public event Action OnCall
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCall(Action value) { }

	[CompilerGenerated]
	public void remove_OnCall(Action value) { }

}

