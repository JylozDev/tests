//Type is in global namespace

[DefaultMember("Item")]
public abstract class AkBaseArray : IDisposable
{
	[CompilerGenerated]
	private int <Capacity>k__BackingField; //Field offset: 0x0
	private IntPtr m_Buffer; //Field offset: 0x0

	public private int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 60
		 set { } //Length: 75
	}

	protected abstract int StructureSize
	{
		 get { } //Length: 0
	}

	public AkBaseArray`1(int capacity) { }

	protected abstract void CloneIntoReferenceFromIntPtr(IntPtr address, T other) { }

	public override int Count() { }

	protected abstract T CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected override void DefaultConstructAtIntPtr(IntPtr address) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public int get_Capacity() { }

	public T get_Item(int index) { }

	protected abstract int get_StructureSize() { }

	public IntPtr GetBuffer() { }

	protected IntPtr GetObjectPtr(int index) { }

	protected override void ReleaseAllocatedMemoryFromReferenceAtIntPtr(IntPtr address) { }

	[CompilerGenerated]
	private void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

}

