namespace Epic.OnlineServices.Sanctions;

public struct CreatePlayerSanctionAppealOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SanctionAppealReason <Reason>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ReferenceId>k__BackingField; //Field offset: 0x10

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SanctionAppealReason Reason
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String ReferenceId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SanctionAppealReason get_Reason() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ReferenceId() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_Reason(SanctionAppealReason value) { }

	[CompilerGenerated]
	public void set_ReferenceId(Utf8String value) { }

}

