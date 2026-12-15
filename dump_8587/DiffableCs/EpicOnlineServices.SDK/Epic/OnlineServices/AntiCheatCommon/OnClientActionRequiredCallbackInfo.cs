namespace Epic.OnlineServices.AntiCheatCommon;

public struct OnClientActionRequiredCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonClientAction <ClientAction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private AntiCheatCommonClientActionReason <ActionReasonCode>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Utf8String <ActionReasonDetailsString>k__BackingField; //Field offset: 0x18

	public AntiCheatCommonClientActionReason ActionReasonCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String ActionReasonDetailsString
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AntiCheatCommonClientAction ClientAction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientActionReason get_ActionReasonCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ActionReasonDetailsString() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientAction get_ClientAction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ActionReasonCode(AntiCheatCommonClientActionReason value) { }

	[CompilerGenerated]
	public void set_ActionReasonDetailsString(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientAction(AntiCheatCommonClientAction value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

}

