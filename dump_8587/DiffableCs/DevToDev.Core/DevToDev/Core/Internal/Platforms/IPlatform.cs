namespace DevToDev.Core.Internal.Platforms;

internal interface IPlatform : IReleasable
{

	public event Action OnApplicationEnterBackground
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnApplicationEnterForeground
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnApplicationStart
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnApplicationStop
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public void add_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public void add_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public void add_OnApplicationStop(Action value) { }

	public void CoppaControlEnable() { }

	public ApplicationInfo GetApplicationInfo() { }

	public DeviceInfo GetDeviceInfo() { }

	public Task<DisplayInfo> GetDisplayInfo() { }

	public void Initialize() { }

	[CompilerGenerated]
	public void remove_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public void remove_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public void remove_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public void remove_OnApplicationStop(Action value) { }

	public bool ValidateReadinessForInitialization() { }

}

