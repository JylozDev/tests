namespace Epic.OnlineServices.Platform;

public struct InitializeOptions
{
	[CompilerGenerated]
	private IntPtr <AllocateMemoryFunction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntPtr <ReallocateMemoryFunction>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private IntPtr <ReleaseMemoryFunction>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <ProductName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <ProductVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IntPtr <Reserved>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IntPtr <SystemInitializeOptions>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<InitializeThreadAffinity> <OverrideThreadAffinity>k__BackingField; //Field offset: 0x38

	public IntPtr AllocateMemoryFunction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<InitializeThreadAffinity> OverrideThreadAffinity
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 43
		[CompilerGenerated]
		 set { } //Length: 40
	}

	public Utf8String ProductName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ProductVersion
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntPtr ReallocateMemoryFunction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IntPtr ReleaseMemoryFunction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IntPtr Reserved
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IntPtr SystemInitializeOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_AllocateMemoryFunction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<InitializeThreadAffinity> get_OverrideThreadAffinity() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ProductName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ProductVersion() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ReallocateMemoryFunction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ReleaseMemoryFunction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_Reserved() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_SystemInitializeOptions() { }

	[CompilerGenerated]
	public void set_AllocateMemoryFunction(IntPtr value) { }

	[CompilerGenerated]
	public void set_OverrideThreadAffinity(Nullable<InitializeThreadAffinity> value) { }

	[CompilerGenerated]
	public void set_ProductName(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductVersion(Utf8String value) { }

	[CompilerGenerated]
	public void set_ReallocateMemoryFunction(IntPtr value) { }

	[CompilerGenerated]
	public void set_ReleaseMemoryFunction(IntPtr value) { }

	[CompilerGenerated]
	public void set_Reserved(IntPtr value) { }

	[CompilerGenerated]
	public void set_SystemInitializeOptions(IntPtr value) { }

}

