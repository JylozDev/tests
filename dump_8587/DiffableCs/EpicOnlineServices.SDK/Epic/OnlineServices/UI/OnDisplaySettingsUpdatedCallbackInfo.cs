namespace Epic.OnlineServices.UI;

public struct OnDisplaySettingsUpdatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsVisible>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <IsExclusiveInput>k__BackingField; //Field offset: 0x9

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsExclusiveInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsVisible
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsExclusiveInput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsVisible() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_IsExclusiveInput(bool value) { }

	[CompilerGenerated]
	public void set_IsVisible(bool value) { }

}

