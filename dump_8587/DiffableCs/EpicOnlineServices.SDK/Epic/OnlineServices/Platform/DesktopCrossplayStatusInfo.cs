namespace Epic.OnlineServices.Platform;

public struct DesktopCrossplayStatusInfo
{
	[CompilerGenerated]
	private DesktopCrossplayStatus <Status>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <ServiceInitResult>k__BackingField; //Field offset: 0x4

	public int ServiceInitResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DesktopCrossplayStatus Status
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ServiceInitResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public DesktopCrossplayStatus get_Status() { }

	[CompilerGenerated]
	public void set_ServiceInitResult(int value) { }

	[CompilerGenerated]
	public void set_Status(DesktopCrossplayStatus value) { }

}

