namespace Epic.OnlineServices.CustomInvites;

public struct FinalizeInviteOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <CustomInviteId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Result <ProcessingResult>k__BackingField; //Field offset: 0x18

	public Utf8String CustomInviteId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Result ProcessingResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId TargetUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CustomInviteId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ProcessingResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_CustomInviteId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ProcessingResult(Result value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

