namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = False, Inherited = False)]
internal sealed class LibraryImportAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <LibraryName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <EntryPoint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private StringMarshalling <StringMarshalling>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Type <StringMarshallingCustomType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <SetLastError>k__BackingField; //Field offset: 0x30

	public string EntryPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string LibraryName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SetLastError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public StringMarshalling StringMarshalling
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Type StringMarshallingCustomType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LibraryImportAttribute(string libraryName) { }

	[CompilerGenerated]
	public string get_EntryPoint() { }

	[CompilerGenerated]
	public string get_LibraryName() { }

	[CompilerGenerated]
	public bool get_SetLastError() { }

	[CompilerGenerated]
	public StringMarshalling get_StringMarshalling() { }

	[CompilerGenerated]
	public Type get_StringMarshallingCustomType() { }

	[CompilerGenerated]
	public void set_EntryPoint(string value) { }

	[CompilerGenerated]
	public void set_SetLastError(bool value) { }

	[CompilerGenerated]
	public void set_StringMarshalling(StringMarshalling value) { }

	[CompilerGenerated]
	public void set_StringMarshallingCustomType(Type value) { }

}

