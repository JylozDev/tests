namespace Epic.OnlineServices.KWS;

public struct PermissionStatus
{
	[CompilerGenerated]
	private Utf8String <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private KWSPermissionStatus <Status>k__BackingField; //Field offset: 0x8

	public Utf8String Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public KWSPermissionStatus Status
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public KWSPermissionStatus get_Status() { }

	[CompilerGenerated]
	public void set_Name(Utf8String value) { }

	[CompilerGenerated]
	public void set_Status(KWSPermissionStatus value) { }

}

