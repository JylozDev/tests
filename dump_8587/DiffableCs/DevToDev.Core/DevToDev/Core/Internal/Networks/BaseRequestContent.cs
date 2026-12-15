namespace DevToDev.Core.Internal.Networks;

internal abstract class BaseRequestContent
{
	[CompilerGenerated]
	private string <ContentUuid>k__BackingField; //Field offset: 0x10

	public abstract IContentData Content
	{
		 get { } //Length: 0
	}

	public string ContentUuid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public abstract string PrettyJson
	{
		 get { } //Length: 0
	}

	protected BaseRequestContent() { }

	public abstract IContentData get_Content() { }

	[CompilerGenerated]
	public string get_ContentUuid() { }

	public abstract string get_PrettyJson() { }

	public abstract List<RequestHeader> GetHeaders() { }

	[CompilerGenerated]
	public void set_ContentUuid(string value) { }

}

