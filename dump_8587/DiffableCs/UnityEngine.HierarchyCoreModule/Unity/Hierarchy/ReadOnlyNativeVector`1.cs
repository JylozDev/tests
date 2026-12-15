namespace Unity.Hierarchy;

[DefaultMember("Item")]
[IsReadOnly]
internal struct ReadOnlyNativeVector
{
	private readonly IntPtr m_Ptr; //Field offset: 0x0
	private readonly int m_Count; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 114
	}

	public ReadOnlyNativeVector`1(IntPtr ptr, int size) { }

	public int get_Count() { }

	public T get_Item(int index) { }

}

