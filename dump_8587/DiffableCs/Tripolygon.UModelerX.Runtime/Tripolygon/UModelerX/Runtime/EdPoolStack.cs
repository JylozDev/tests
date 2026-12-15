namespace Tripolygon.UModelerX.Runtime;

public class EdPoolStack
{
	private const int defaultCapacity = 4; //Field offset: 0x0
	private static readonly Int32[] emptyArray; //Field offset: 0x0
	[SerializeField]
	private Int32[] array; //Field offset: 0x10
	[SerializeField]
	private int size; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 4
	}

	private static EdPoolStack() { }

	public EdPoolStack() { }

	public EdPoolStack(int capacity) { }

	public void Clear() { }

	public void Clone(EdPoolStack destStack) { }

	public void Copy(EdPoolStack destStack) { }

	public string DebugString() { }

	public int Get(int index) { }

	public int get_Count() { }

	public int GetLastestItem() { }

	public int IndexOf(int id) { }

	public int Peek() { }

	public int Pop() { }

	public void Push(int item) { }

	public void Set(int index, int value) { }

}

