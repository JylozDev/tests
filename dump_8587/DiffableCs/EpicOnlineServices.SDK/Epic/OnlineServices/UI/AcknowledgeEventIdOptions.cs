namespace Epic.OnlineServices.UI;

public struct AcknowledgeEventIdOptions
{
	[CompilerGenerated]
	private ulong <UiEventId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Result <Result>k__BackingField; //Field offset: 0x8

	public Result Result
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong UiEventId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_Result() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_UiEventId() { }

	[CompilerGenerated]
	public void set_Result(Result value) { }

	[CompilerGenerated]
	public void set_UiEventId(ulong value) { }

}

