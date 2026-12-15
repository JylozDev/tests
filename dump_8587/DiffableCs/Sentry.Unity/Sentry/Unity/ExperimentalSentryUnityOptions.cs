namespace Sentry.Unity;

public class ExperimentalSentryUnityOptions
{
	[CompilerGenerated]
	[SerializeField]
	private MacosBackend <MacosBackend>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private WindowsBackend <WindowsBackend>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[SerializeField]
	private LinuxBackend <LinuxBackend>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableNativeAppHangTracking>k__BackingField; //Field offset: 0x1C

	public bool EnableNativeAppHangTracking
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LinuxBackend LinuxBackend
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MacosBackend MacosBackend
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public WindowsBackend WindowsBackend
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ExperimentalSentryUnityOptions() { }

	[CompilerGenerated]
	public bool get_EnableNativeAppHangTracking() { }

	[CompilerGenerated]
	public LinuxBackend get_LinuxBackend() { }

	[CompilerGenerated]
	public MacosBackend get_MacosBackend() { }

	[CompilerGenerated]
	public WindowsBackend get_WindowsBackend() { }

	[CompilerGenerated]
	public void set_EnableNativeAppHangTracking(bool value) { }

	[CompilerGenerated]
	public void set_LinuxBackend(LinuxBackend value) { }

	[CompilerGenerated]
	public void set_MacosBackend(MacosBackend value) { }

	[CompilerGenerated]
	public void set_WindowsBackend(WindowsBackend value) { }

}

