namespace Utils.JobsUtility;

public struct NativeGridList : IDisposable
{
	internal struct ParallelWriter : IDisposable
	{
		private ParallelWriter<T> _bucketArray; //Field offset: 0x0
		private readonly float2 _rectPosition; //Field offset: 0x0
		private readonly float2 _rectSize; //Field offset: 0x0
		private readonly int2 _gridSize; //Field offset: 0x0

		public ParallelWriter(NativeGridList<T> nativeGridList, Allocator allocator) { }

		[IsReadOnly]
		public void AddNoResize(float2 position, T element) { }

		public override void Dispose() { }

	}

	private readonly float2 _rectPosition; //Field offset: 0x0
	private readonly float2 _rectSize; //Field offset: 0x0
	private readonly int2 _gridSize; //Field offset: 0x0
	private NativeParallelMultiBucketArray<T> _bucketArray; //Field offset: 0x0

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 113
	}

	public NativeGridList`1(float2 rectPosition, float2 rectSize, int2 gridSize, int cellCapacity, Allocator allocator) { }

	[IsReadOnly]
	public void Add(float2 position, T element) { }

	[IsReadOnly]
	public ParallelWriter<T> AsParallelWriter(Allocator allocator) { }

	public override void Dispose() { }

	[IsReadOnly]
	public int get_Count() { }

	private static int GetCellIndex(float2 position, float2 rectPosition, float2 rectSize, int2 gridSize) { }

	[IsReadOnly]
	public NativeList<T> GetValues(int cellIndex) { }

}

