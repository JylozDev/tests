namespace Tripolygon.UModelerX.Runtime;

internal struct CommandItemInfo
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x8

	public int Index
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CommandItemInfo(int index, string name) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Index() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	public virtual string ToString() { }

}

