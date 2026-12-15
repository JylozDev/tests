namespace Models.Models.OpenCloseRequest;

public class OpenCloseRequestModel
{
	[CompilerGenerated]
	private bool <IsRequested>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private OpenCloseInputDescription <Request>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <SourceEntityId>k__BackingField; //Field offset: 0x20

	public private bool IsRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private OpenCloseInputDescription Request
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int SourceEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public OpenCloseRequestModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_IsRequested() { }

	[CompilerGenerated]
	public OpenCloseInputDescription get_Request() { }

	[CompilerGenerated]
	public int get_SourceEntityId() { }

	[CompilerGenerated]
	private void set_IsRequested(bool value) { }

	[CompilerGenerated]
	private void set_Request(OpenCloseInputDescription value) { }

	[CompilerGenerated]
	private void set_SourceEntityId(int value) { }

	public void SetRequest(OpenCloseInputDescription request, int sourceEntityId) { }

}

