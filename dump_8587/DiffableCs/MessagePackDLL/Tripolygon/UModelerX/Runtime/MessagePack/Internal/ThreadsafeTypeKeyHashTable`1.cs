namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal class ThreadsafeTypeKeyHashTable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public TValue value; //Field offset: 0x0

		public <>c__DisplayClass5_0() { }

		internal TValue <TryAdd>b__0(Type _) { }

	}

	private class Entry
	{
		public Type Key; //Field offset: 0x0
		public TValue Value; //Field offset: 0x0
		public int Hash; //Field offset: 0x0
		public Entry<TValue> Next; //Field offset: 0x0

		public Entry() { }

		private int Count() { }

		public virtual string ToString() { }

	}

	private Entry<TValue>[] buckets; //Field offset: 0x0
	private int size; //Field offset: 0x0
	private readonly object writerLock; //Field offset: 0x0
	private readonly float loadFactor; //Field offset: 0x0

	public ThreadsafeTypeKeyHashTable`1(int capacity = 4, float loadFactor = 0,75) { }

	private bool AddToBuckets(Entry<TValue>[] buckets, Type newKey, Entry<TValue> newEntryOrNull, Func<Type, TValue> valueFactory, out TValue resultingValue) { }

	private static int CalculateCapacity(int collectionSize, float loadFactor) { }

	public TValue GetOrAdd(Type key, Func<Type, TValue> valueFactory) { }

	public bool TryAdd(Type key, TValue value) { }

	public bool TryAdd(Type key, Func<Type, TValue> valueFactory) { }

	private bool TryAddInternal(Type key, Func<Type, TValue> valueFactory, out TValue resultingValue) { }

	public bool TryGetValue(Type key, out TValue value) { }

	private static void VolatileWrite(ref Entry<TValue> location, Entry<TValue> value) { }

	private static void VolatileWrite(ref Entry<TValue>[] location, Entry<TValue>[] value) { }

}

