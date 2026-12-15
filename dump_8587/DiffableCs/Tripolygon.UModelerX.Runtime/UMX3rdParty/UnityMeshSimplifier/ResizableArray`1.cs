namespace UMX3rdParty.UnityMeshSimplifier;

[DefaultMember("Item")]
internal sealed class ResizableArray
{
	private static T[] emptyArr; //Field offset: 0x0
	private int length; //Field offset: 0x0
	private T[] items; //Field offset: 0x0

	public T[] Data
	{
		 get { } //Length: 5
	}

	public T Item
	{
		 get { } //Length: 66
		 set { } //Length: 65
	}

	public int Length
	{
		 get { } //Length: 4
	}

	private static ResizableArray`1() { }

	public ResizableArray`1(int capacity) { }

	public ResizableArray`1(int capacity, int length) { }

	public ResizableArray`1(T[] initialArray) { }

	public void Add(T item) { }

	public void Clear() { }

	public T[] get_Data() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	private void IncreaseCapacity(int capacity) { }

	public void Resize(int length, bool trimExess = false, bool clearMemory = false) { }

	public void set_Item(int index, T value) { }

	public T[] ToArray() { }

	public void TrimExcess() { }

}

