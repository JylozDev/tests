namespace Epic.OnlineServices.Reports;

public struct SendPlayerBehaviorReportOptions
{
	[CompilerGenerated]
	private ProductUserId <ReporterUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <ReportedUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private PlayerReportsCategory <Category>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <Message>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <Context>k__BackingField; //Field offset: 0x20

	public PlayerReportsCategory Category
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Context
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String Message
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId ReportedUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId ReporterUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public PlayerReportsCategory get_Category() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Context() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Message() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ReportedUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ReporterUserId() { }

	[CompilerGenerated]
	public void set_Category(PlayerReportsCategory value) { }

	[CompilerGenerated]
	public void set_Context(Utf8String value) { }

	[CompilerGenerated]
	public void set_Message(Utf8String value) { }

	[CompilerGenerated]
	public void set_ReportedUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ReporterUserId(ProductUserId value) { }

}

