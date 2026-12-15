namespace Epic.OnlineServices.Ecom;

public struct CatalogRelease
{
	[CompilerGenerated]
	private Utf8String[] <CompatibleAppIds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <CompatiblePlatforms>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ReleaseNote>k__BackingField; //Field offset: 0x10

	public Utf8String[] CompatibleAppIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String[] CompatiblePlatforms
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ReleaseNote
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_CompatibleAppIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_CompatiblePlatforms() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ReleaseNote() { }

	[CompilerGenerated]
	public void set_CompatibleAppIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_CompatiblePlatforms(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_ReleaseNote(Utf8String value) { }

}

