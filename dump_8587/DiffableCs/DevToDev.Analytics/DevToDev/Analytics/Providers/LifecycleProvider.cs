namespace DevToDev.Analytics.Providers;

internal class LifecycleProvider : ILifecycleProvider, IReleasable
{
	[CompilerGenerated]
	private Action OnApplicationStart; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnApplicationEnterForeground; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnApplicationEnterBackground; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnApplicationStop; //Field offset: 0x28

	public override event Action OnApplicationEnterBackground
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationEnterForeground
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationStart
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationStop
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public LifecycleProvider() { }

	[CompilerGenerated]
	public override void add_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationStop(Action value) { }

	public override void Initialize() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationStop(Action value) { }

	public override bool ValidateReadinessForInitialization() { }

}

