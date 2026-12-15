namespace Framework.Replication.Enum;

[Nullable(0)]
[NullableContext(1)]
public struct EnumEnumerator : IEnumerator<T>, IEnumerator, IDisposable
{
	private readonly IEnum<T> _enum; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private int _index; //Field offset: 0x0
	[CompilerGenerated]
	private T <Current>k__BackingField; //Field offset: 0x0

	public private override T Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Nullable(2)]
	private override object System.Collections.IEnumerator.Current
	{
		[NullableContext(2)]
		private get { } //Length: 37
	}

	public EnumEnumerator`1(IEnum<T> enum) { }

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

