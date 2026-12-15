namespace Framework.Replication.Data.ReferenceMap;

[Nullable(0)]
[NullableContext(1)]
public struct ReferenceMapDataEnumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
{
	private readonly IEnum<TKey> _enum; //Field offset: 0x0
	private readonly List<TValue> _items; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private int _index; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	private KeyValuePair<TKey, TValue> <Current>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	public private override KeyValuePair<TKey, TValue> Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 96
	}

	public ReferenceMapDataEnumerator`2(IEnum<TKey> enum, List<TValue> items) { }

	public override void Dispose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public override KeyValuePair<TKey, TValue> get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_Current(KeyValuePair<TKey, TValue> value) { }

	private override object System.Collections.IEnumerator.get_Current() { }

}

