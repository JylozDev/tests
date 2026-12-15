namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

public class ByteArrayStringHashTable : IEnumerable<KeyValuePair`2<String, Int32>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__10 : IEnumerator<KeyValuePair`2<String, Int32>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, Int32> <>2__current; //Field offset: 0x18
		public ByteArrayStringHashTable <>4__this; //Field offset: 0x28
		private Entry[][] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private Entry[] <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48

		private override KeyValuePair<String, Int32> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetEnumerator>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, Int32> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private struct Entry
	{
		public Byte[] Key; //Field offset: 0x0
		public int Value; //Field offset: 0x8

		public virtual string ToString() { }

	}

	private readonly Entry[][] buckets; //Field offset: 0x10
	private readonly ulong indexFor; //Field offset: 0x18

	public ByteArrayStringHashTable(int capacity) { }

	public ByteArrayStringHashTable(int capacity, float loadFactor) { }

	public void Add(string key, int value) { }

	public void Add(Byte[] key, int value) { }

	private static ulong ByteArrayGetHashCode(Byte[] x, int offset, int count) { }

	private static int CalculateCapacity(int collectionSize, float loadFactor) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__10))]
	public override IEnumerator<KeyValuePair`2<String, Int32>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private bool TryAddInternal(Byte[] key, int value) { }

	public bool TryGetValue(ArraySegment<Byte> key, out int value) { }

}

