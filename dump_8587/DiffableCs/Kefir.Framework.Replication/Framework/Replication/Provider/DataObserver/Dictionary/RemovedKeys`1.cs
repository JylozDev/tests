namespace Framework.Replication.Provider.DataObserver.Dictionary;

[IsReadOnly]
public struct RemovedKeys : IEnumerable<T>, IEnumerable
{
	[Nullable(0)]
	[NullableContext(1)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
		private readonly IndexedQueue<RemovedKey`1<T>> _removed; //Field offset: 0x0
		private readonly int _end; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		[CompilerGenerated]
		private T <Current>k__BackingField; //Field offset: 0x0

		public private override T Current
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 210
			[CompilerGenerated]
			private set { } //Length: 247
		}

		[Nullable(2)]
		private override object System.Collections.IEnumerator.Current
		{
			[NullableContext(2)]
			private get { } //Length: 253
		}

		public Enumerator(IndexedQueue<RemovedKey`1<T>> removed, int index, int end) { }

		public override void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		[CompilerGenerated]
		private void set_Current(T value) { }

		[NullableContext(2)]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly IndexedQueue<RemovedKey`1<T>> _removed; //Field offset: 0x0
	private readonly int _first; //Field offset: 0x0
	public readonly int Count; //Field offset: 0x0

	public RemovedKeys`1(IndexedQueue<RemovedKey`1<T>> removed, int sinceTick) { }

	public Enumerator<T> GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

