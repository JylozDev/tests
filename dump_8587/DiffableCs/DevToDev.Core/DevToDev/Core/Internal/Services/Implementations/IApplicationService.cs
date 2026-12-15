namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IApplicationService : IReleasable
{

	public event Func<Task> OnApplicationActivate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnApplicationDeactivate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public string ApplicationVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnApplicationActivate(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnApplicationDeactivate(Func<Task> value) { }

	public string get_ApplicationVersion() { }

	public void Initialize() { }

	[CompilerGenerated]
	public void remove_OnApplicationActivate(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnApplicationDeactivate(Func<Task> value) { }

	public void set_ApplicationVersion(string value) { }

	public bool ValidateReadinessForInitialization() { }

}

