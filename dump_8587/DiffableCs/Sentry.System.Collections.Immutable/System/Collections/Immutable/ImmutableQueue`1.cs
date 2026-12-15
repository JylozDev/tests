namespace System.Collections.Immutable;

[DebuggerDisplay("IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableQueue : IImmutableQueue<T>, IEnumerable<T>, IEnumerable
{
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Nullable(0)]
	internal struct Enumerator
	{
		private readonly ImmutableQueue<T> _originalQueue; //Field offset: 0x0
		private ImmutableStack<T> _remainingForwardsStack; //Field offset: 0x0
		private ImmutableStack<T> _remainingBackwardsStack; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 547
		}

		internal Enumerator(ImmutableQueue<T> queue) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly ImmutableQueue<T> _originalQueue; //Field offset: 0x0
		private ImmutableStack<T> _remainingForwardsStack; //Field offset: 0x0
		private ImmutableStack<T> _remainingBackwardsStack; //Field offset: 0x0
		private bool _disposed; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 394
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 167
		}

		internal EnumeratorObject(ImmutableQueue<T> queue) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private void ThrowIfDisposed() { }

	}

	private static readonly ImmutableQueue<T> s_EmptyField; //Field offset: 0x0
	private readonly ImmutableStack<T> _backwards; //Field offset: 0x0
	private readonly ImmutableStack<T> _forwards; //Field offset: 0x0
	private ImmutableStack<T> _backwardsReversed; //Field offset: 0x0

	private ImmutableStack<T> BackwardsReversed
	{
		private get { } //Length: 80
	}

	public static ImmutableQueue<T> Empty
	{
		 get { } //Length: 153
	}

	public override bool IsEmpty
	{
		 get { } //Length: 46
	}

	private static ImmutableQueue`1() { }

	internal ImmutableQueue`1(ImmutableStack<T> forwards, ImmutableStack<T> backwards) { }

	public ImmutableQueue<T> Clear() { }

	public ImmutableQueue<T> Dequeue() { }

	public ImmutableQueue<T> Dequeue(out T value) { }

	public ImmutableQueue<T> Enqueue(T value) { }

	private ImmutableStack<T> get_BackwardsReversed() { }

	public static ImmutableQueue<T> get_Empty() { }

	public override bool get_IsEmpty() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public override T Peek() { }

	public T PeekRef() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override IImmutableQueue<T> System.Collections.Immutable.IImmutableQueue<T>.Clear() { }

	private override IImmutableQueue<T> System.Collections.Immutable.IImmutableQueue<T>.Dequeue() { }

	private override IImmutableQueue<T> System.Collections.Immutable.IImmutableQueue<T>.Enqueue(T value) { }

}

