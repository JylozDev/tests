namespace Utils.JobsUtility;

public struct NativeParallelMultiBucketArray : IDisposable
{
	private struct Bucket : IDisposable
	{
		public NativeList<T> Data; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 112
		}

		public int Count
		{
			 get { } //Length: 112
		}

		public Bucket(int capacity, Allocator allocator) { }

		public void Clear() { }

		public override void Dispose() { }

		public void Dispose(JobHandle jobHandle) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public ParallelWriter<T> GetParallelWriter() { }

		public ReadOnly<T> GetReadOnly() { }

		public void SetCapacity(int capacity) { }

	}

	internal struct ParallelWriter : IDisposable
	{
		private UnsafeList<ParallelWriter<T>> _parallelWriters; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 112
		}

		public ParallelWriter(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator) { }

		[IsReadOnly]
		public void AddNoResize(int id, T element) { }

		public override void Dispose() { }

		public void Dispose(JobHandle jobHandle) { }

		public int get_Count() { }

		public ParallelWriterArray1<T> GetParallelWritersArray1() { }

		public ParallelWriterArray2<T> GetParallelWritersArray2() { }

		public ParallelWriterArray3<T> GetParallelWritersArray3() { }

		public ParallelWriterArray4<T> GetParallelWritersArray4() { }

		public ParallelWriterArray5<T> GetParallelWritersArray5() { }

	}

	internal struct ReadOnly : IDisposable
	{
		private UnsafeList<ReadOnly<T>> _readOnlyList; //Field offset: 0x0

		public ReadOnly(NativeParallelMultiBucketArray<T> nativeParallelMultiBucketArray, int bucketsCount, Allocator allocator) { }

		public override void Dispose() { }

		[IsReadOnly]
		public ReadOnly<T> Get(int id) { }

	}

	private readonly int _bucketsCount; //Field offset: 0x0
	private UnsafeList<Bucket<T>> _buckets; //Field offset: 0x0

	public int BucketsCount
	{
		[IsReadOnly]
		 get { } //Length: 113
	}

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 256
	}

	public NativeParallelMultiBucketArray`1(int bucketsCount, int bucketCapacity, Allocator allocator) { }

	[IsReadOnly]
	public ParallelWriter<T> AsParallelWriter(Allocator allocator) { }

	[IsReadOnly]
	public ReadOnly<T> AsReadOnly(Allocator allocator) { }

	public void Clear() { }

	public override void Dispose() { }

	public void Dispose(JobHandle jobHandle) { }

	[IsReadOnly]
	public int ElementsCountInAllBuckets() { }

	[IsReadOnly]
	public int get_BucketsCount() { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int GetCount(int id) { }

	[IsReadOnly]
	public NativeList<T> GetValues(int id) { }

	[IsReadOnly]
	public void SetCapacity(int capacity) { }

}

