namespace DevToDev.Analytics.UnityWrapper.Windows;

internal sealed class DTDAnalyticsConfiguration
{
	[CompilerGenerated]
	private DTDLogLevel <LogLevel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <CurrentLevel>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ApplicationVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DTDTrackingStatus <TrackingAvailability>k__BackingField; //Field offset: 0x30

	public string ApplicationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Int32> CurrentLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public DTDLogLevel LogLevel
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DTDTrackingStatus TrackingAvailability
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DTDAnalyticsConfiguration() { }

	internal DTDAnalyticsConfiguration Clone() { }

	[CompilerGenerated]
	public string get_ApplicationVersion() { }

	[CompilerGenerated]
	public Nullable<Int32> get_CurrentLevel() { }

	[CompilerGenerated]
	public DTDLogLevel get_LogLevel() { }

	[CompilerGenerated]
	public DTDTrackingStatus get_TrackingAvailability() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	public void set_ApplicationVersion(string value) { }

	[CompilerGenerated]
	public void set_CurrentLevel(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_LogLevel(DTDLogLevel value) { }

	[CompilerGenerated]
	public void set_TrackingAvailability(DTDTrackingStatus value) { }

	[CompilerGenerated]
	public void set_UserId(string value) { }

	public virtual string ToString() { }

}

