namespace System.Collections.Immutable;

[DebuggerDisplay("IsEmpty = {IsEmpty}; Top = {_head}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableStack : IImmutableStack<T>, IEnumerable<T>, IEnumerable
{
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[Nullable(0)]
	internal struct Enumerator
	{
		private readonly ImmutableStack<T> _originalStack; //Field offset: 0x0
		private ImmutableStack<T> _remainingStack; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 405
		}

		internal Enumerator(ImmutableStack<T> stack) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly ImmutableStack<T> _originalStack; //Field offset: 0x0
		private ImmutableStack<T> _remainingStack; //Field offset: 0x0
		private bool _disposed; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 286
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 167
		}

		internal EnumeratorObject(ImmutableStack<T> stack) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private void ThrowIfDisposed() { }

	}

	private static readonly ImmutableStack<T> s_EmptyField; //Field offset: 0x0
	private readonly T _head; //Field offset: 0x0
	private readonly ImmutableStack<T> _tail; //Field offset: 0x0

	public static ImmutableStack<T> Empty
	{
		 get { } //Length: 153
	}

	public override bool IsEmpty
	{
		 get { } //Length: 47
	}

	private static ImmutableStack`1() { }

	private ImmutableStack`1() { }

	private ImmutableStack`1(T head, ImmutableStack<T> tail) { }

	public ImmutableStack<T> Clear() { }

	public static ImmutableStack<T> get_Empty() { }

	public override bool get_IsEmpty() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public override T Peek() { }

	public T PeekRef() { }

	public ImmutableStack<T> Pop() { }

	public ImmutableStack<T> Pop(out T value) { }

	public ImmutableStack<T> Push(T value) { }

	internal ImmutableStack<T> Reverse() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override IImmutableStack<T> System.Collections.Immutable.IImmutableStack<T>.Clear() { }

	private override IImmutableStack<T> System.Collections.Immutable.IImmutableStack<T>.Pop() { }

	private override IImmutableStack<T> System.Collections.Immutable.IImmutableStack<T>.Push(T value) { }

}

