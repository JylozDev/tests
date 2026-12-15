namespace Epic.OnlineServices.AntiCheatClient;

public struct OnClientIntegrityViolatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AntiCheatClientViolationType <ViolationType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ViolationMessage>k__BackingField; //Field offset: 0x10

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String ViolationMessage
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AntiCheatClientViolationType ViolationType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ViolationMessage() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatClientViolationType get_ViolationType() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ViolationMessage(Utf8String value) { }

	[CompilerGenerated]
	public void set_ViolationType(AntiCheatClientViolationType value) { }

}

