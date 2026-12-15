namespace Content;

public sealed class ContentContext
{
	private static ContentContext _instance; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PoolRegistry <PoolRegistry>k__BackingField; //Field offset: 0x10

	public static ContentContext Instance
	{
		 get { } //Length: 54
	}

	public PoolRegistry PoolRegistry
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContentContext() { }

	public static ContentContext get_Instance() { }

	[CompilerGenerated]
	public PoolRegistry get_PoolRegistry() { }

}

