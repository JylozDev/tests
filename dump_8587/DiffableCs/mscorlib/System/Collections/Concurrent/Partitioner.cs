namespace System.Collections.Concurrent;

public static class Partitioner
{
	[CompilerGenerated]
	private sealed class <CreateRanges>d__9 : IEnumerable<Tuple`2<Int32, Int32>>, IEnumerable, IEnumerator<Tuple`2<Int32, Int32>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Tuple<Int32, Int32> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int fromInclusive; //Field offset: 0x24
		public int <>3__fromInclusive; //Field offset: 0x28
		private int rangeSize; //Field offset: 0x2C
		public int <>3__rangeSize; //Field offset: 0x30
		private int toExclusive; //Field offset: 0x34
		public int <>3__toExclusive; //Field offset: 0x38
		private bool <shouldQuit>5__2; //Field offset: 0x3C
		private int <i>5__3; //Field offset: 0x40

		private override Tuple<Int32, Int32> System.Collections.Generic.IEnumerator<System.Tuple<System.Int32,System.Int32>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <CreateRanges>d__9(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Tuple`2<Int32, Int32>> System.Collections.Generic.IEnumerable<System.Tuple<System.Int32,System.Int32>>.GetEnumerator() { }

		[DebuggerHidden]
		private override Tuple<Int32, Int32> System.Collections.Generic.IEnumerator<System.Tuple<System.Int32,System.Int32>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private abstract class DynamicPartitionEnumerator_Abstract : IEnumerator<KeyValuePair`2<Int64, TSource>>, IDisposable, IEnumerator
	{
		protected static int s_defaultMaxChunkSize; //Field offset: 0x0
		protected readonly TSourceReader _sharedReader; //Field offset: 0x0
		protected SharedInt _currentChunkSize; //Field offset: 0x0
		protected SharedInt _localOffset; //Field offset: 0x0
		private int _doublingCountdown; //Field offset: 0x0
		protected readonly int _maxChunkSize; //Field offset: 0x0
		protected readonly SharedLong _sharedIndex; //Field offset: 0x0

		public abstract KeyValuePair<Int64, TSource> Current
		{
			 get { } //Length: 0
		}

		protected abstract bool HasNoElementsLeft
		{
			 get { } //Length: 0
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 75
		}

		private static DynamicPartitionEnumerator_Abstract`2() { }

		protected DynamicPartitionEnumerator_Abstract`2(TSourceReader sharedReader, SharedLong sharedIndex, bool useSingleChunking) { }

		public abstract void Dispose() { }

		public abstract KeyValuePair<Int64, TSource> get_Current() { }

		protected abstract bool get_HasNoElementsLeft() { }

		protected abstract bool GrabNextChunk(int requestedChunkSize) { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private class DynamicPartitionerForIEnumerable : OrderablePartitioner<TSource>
	{
		private class InternalPartitionEnumerable : IEnumerable<KeyValuePair`2<Int64, TSource>>, IEnumerable, IDisposable
		{
			private readonly IEnumerator<TSource> _sharedReader; //Field offset: 0x0
			private SharedLong _sharedIndex; //Field offset: 0x0
			private KeyValuePair<Int64, TSource>[] _fillBuffer; //Field offset: 0x0
			private int _fillBufferSize; //Field offset: 0x0
			private int _fillBufferCurrentPosition; //Field offset: 0x0
			private int _activeCopiers; //Field offset: 0x0
			private SharedBool _hasNoElementsLeft; //Field offset: 0x0
			private SharedBool _sourceDepleted; //Field offset: 0x0
			private object _sharedLock; //Field offset: 0x0
			private bool _disposed; //Field offset: 0x0
			private SharedInt _activePartitionCount; //Field offset: 0x0
			private readonly bool _useSingleChunking; //Field offset: 0x0

			internal InternalPartitionEnumerable(IEnumerator<TSource> sharedReader, bool useSingleChunking, bool isStaticPartitioning) { }

			public override void Dispose() { }

			public override IEnumerator<KeyValuePair`2<Int64, TSource>> GetEnumerator() { }

			internal bool GrabChunk(KeyValuePair<Int64, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed) { }

			internal bool GrabChunk_Buffered(KeyValuePair<Int64, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed) { }

			internal bool GrabChunk_Single(KeyValuePair<Int64, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed) { }

			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			private void TryCopyFromFillBuffer(KeyValuePair<Int64, TSource>[] destArray, int requestedChunkSize, ref int actualNumElementsGrabbed) { }

		}

		private class InternalPartitionEnumerator : DynamicPartitionEnumerator_Abstract<TSource, IEnumerator`1<TSource>>
		{
			private KeyValuePair<Int64, TSource>[] _localList; //Field offset: 0x0
			private readonly SharedBool _hasNoElementsLeft; //Field offset: 0x0
			private readonly SharedInt _activePartitionCount; //Field offset: 0x0
			private InternalPartitionEnumerable<TSource> _enumerable; //Field offset: 0x0

			public virtual KeyValuePair<Int64, TSource> Current
			{
				 get { } //Length: 165
			}

			protected virtual bool HasNoElementsLeft
			{
				 get { } //Length: 38
			}

			internal InternalPartitionEnumerator(IEnumerator<TSource> sharedReader, SharedLong sharedIndex, SharedBool hasNoElementsLeft, SharedInt activePartitionCount, InternalPartitionEnumerable<TSource> enumerable, bool useSingleChunking) { }

			public virtual void Dispose() { }

			public virtual KeyValuePair<Int64, TSource> get_Current() { }

			protected virtual bool get_HasNoElementsLeft() { }

			protected virtual bool GrabNextChunk(int requestedChunkSize) { }

		}

		private IEnumerable<TSource> _source; //Field offset: 0x0
		private readonly bool _useSingleChunking; //Field offset: 0x0

		public virtual bool SupportsDynamicPartitions
		{
			 get { } //Length: 3
		}

		internal DynamicPartitionerForIEnumerable`1(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions) { }

		public virtual bool get_SupportsDynamicPartitions() { }

		public virtual IEnumerable<KeyValuePair`2<Int64, TSource>> GetOrderableDynamicPartitions() { }

	}

	private class SharedBool
	{
		internal bool Value; //Field offset: 0x10

		internal SharedBool(bool value) { }

	}

	private class SharedInt
	{
		internal int Value; //Field offset: 0x10

		internal SharedInt(int value) { }

	}

	private class SharedLong
	{
		internal long Value; //Field offset: 0x10

		internal SharedLong(long value) { }

	}


	public static OrderablePartitioner<TSource> Create(IEnumerable<TSource> source, EnumerablePartitionerOptions partitionerOptions) { }

	public static OrderablePartitioner<Tuple`2<Int32, Int32>> Create(int fromInclusive, int toExclusive) { }

	[IteratorStateMachine(typeof(<CreateRanges>d__9))]
	private static IEnumerable<Tuple`2<Int32, Int32>> CreateRanges(int fromInclusive, int toExclusive, int rangeSize) { }

	private static int GetDefaultChunkSize() { }

}

