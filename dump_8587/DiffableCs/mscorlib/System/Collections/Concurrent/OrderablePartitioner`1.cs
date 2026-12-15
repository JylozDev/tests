namespace System.Collections.Concurrent;

public abstract class OrderablePartitioner : Partitioner<TSource>
{
	private class EnumerableDropIndices : IEnumerable<TSource>, IEnumerable, IDisposable
	{
		private readonly IEnumerable<KeyValuePair`2<Int64, TSource>> _source; //Field offset: 0x0

		public EnumerableDropIndices(IEnumerable<KeyValuePair`2<Int64, TSource>> source) { }

		public override void Dispose() { }

		public override IEnumerator<TSource> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private class EnumeratorDropIndices : IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private readonly IEnumerator<KeyValuePair`2<Int64, TSource>> _source; //Field offset: 0x0

		public override TSource Current
		{
			 get { } //Length: 171
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 187
		}

		public EnumeratorDropIndices(IEnumerator<KeyValuePair`2<Int64, TSource>> source) { }

		public override void Dispose() { }

		public override TSource get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[CompilerGenerated]
	private bool <KeysOrderedInEachPartition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <KeysOrderedAcrossPartitions>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <KeysNormalized>k__BackingField; //Field offset: 0x0

	private bool KeysNormalized
	{
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool KeysOrderedAcrossPartitions
	{
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool KeysOrderedInEachPartition
	{
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected OrderablePartitioner`1(bool keysOrderedInEachPartition, bool keysOrderedAcrossPartitions, bool keysNormalized) { }

	public virtual IEnumerable<TSource> GetDynamicPartitions() { }

	public override IEnumerable<KeyValuePair`2<Int64, TSource>> GetOrderableDynamicPartitions() { }

	[CompilerGenerated]
	private void set_KeysNormalized(bool value) { }

	[CompilerGenerated]
	private void set_KeysOrderedAcrossPartitions(bool value) { }

	[CompilerGenerated]
	private void set_KeysOrderedInEachPartition(bool value) { }

}

