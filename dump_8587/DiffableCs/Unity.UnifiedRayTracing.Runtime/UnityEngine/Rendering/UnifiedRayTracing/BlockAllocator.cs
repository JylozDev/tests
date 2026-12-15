namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct BlockAllocator : IDisposable
{
	internal struct Allocation
	{
		public static readonly Allocation Invalid; //Field offset: 0x0
		public int handle; //Field offset: 0x0
		public Block block; //Field offset: 0x4

		public bool valid
		{
			[IsReadOnly]
			 get { } //Length: 7
		}

		private static Allocation() { }

		[IsReadOnly]
		public bool get_valid() { }

	}

	internal struct Block
	{
		public static readonly Block Invalid; //Field offset: 0x0
		public int offset; //Field offset: 0x0
		public int count; //Field offset: 0x4

		private static Block() { }

	}

	private int m_FreeElementCount; //Field offset: 0x0
	private int m_MaxElementCount; //Field offset: 0x4
	private NativeList<Block> m_freeBlocks; //Field offset: 0x8
	private NativeList<Block> m_usedBlocks; //Field offset: 0x10
	private NativeList<Int32> m_freeSlots; //Field offset: 0x18

	public int allocatedSize
	{
		 get { } //Length: 6
	}

	public int capacity
	{
		 get { } //Length: 4
	}

	public int freeBlocks
	{
		 get { } //Length: 75
	}

	public int freeElementsCount
	{
		 get { } //Length: 3
	}

	public Allocation Allocate(int elementCounts) { }

	private int CalculateGeometricGrowthCapacity(int desiredNewCapacity, int maxAllowedNewCapacity) { }

	public override void Dispose() { }

	public void FreeAllocation(in Allocation allocation) { }

	public int get_allocatedSize() { }

	public int get_capacity() { }

	public int get_freeBlocks() { }

	public int get_freeElementsCount() { }

	public bool GetExpectedGrowthToFitAllocation(int elementCounts, int maxAllowedCapacity, out int newCapacity) { }

	public int Grow(int newDesiredCapacity, int maxAllowedCapacity = 2147483647) { }

	public Allocation GrowAndAllocate(int elementCounts, out int oldCapacity, out int newCapacity) { }

	public Allocation GrowAndAllocate(int elementCounts, int maxAllowedCapacity, out int oldCapacity, out int newCapacity) { }

	public void Initialize(int maxElementCounts) { }

	private int MergeBlockFrontBack(int freeBlockId) { }

	public Allocation[] SplitAllocation(in Allocation allocation, int count) { }

}

