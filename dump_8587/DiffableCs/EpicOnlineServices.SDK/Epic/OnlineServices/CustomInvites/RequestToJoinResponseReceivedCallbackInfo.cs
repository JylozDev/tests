namespace Epic.OnlineServices.CustomInvites;

public struct RequestToJoinResponseReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <FromUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <ToUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RequestToJoinResponse <Response>k__BackingField; //Field offset: 0x18

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId FromUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RequestToJoinResponse Response
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId ToUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_FromUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public RequestToJoinResponse get_Response() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ToUserId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_FromUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_Response(RequestToJoinResponse value) { }

	[CompilerGenerated]
	public void set_ToUserId(ProductUserId value) { }

}

