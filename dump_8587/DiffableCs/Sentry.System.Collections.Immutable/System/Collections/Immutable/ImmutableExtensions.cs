namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableExtensions
{
	[DefaultMember("Item")]
	private class FallbackWrapper : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly IEnumerable<T> _sequence; //Field offset: 0x0
		private IList<T> _collection; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 189
		}

		public override T Item
		{
			 get { } //Length: 274
		}

		internal FallbackWrapper`1(IEnumerable<T> sequence) { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		public override IEnumerator<T> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DefaultMember("Item")]
	private class ListOfTWrapper : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly IList<T> _collection; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 70
		}

		public override T Item
		{
			 get { } //Length: 205
		}

		internal ListOfTWrapper`1(IList<T> collection) { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		public override IEnumerator<T> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}


	[Extension]
	internal static IOrderedCollection<T> AsOrderedCollection(IEnumerable<T> sequence) { }

	[Extension]
	internal static void ClearFastWhenEmpty(Stack<T> stack) { }

	internal static int GetCount(ref IEnumerable<T>& sequence) { }

	[Extension]
	internal static DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerableDisposable(IEnumerable<T> enumerable) { }

	[NullableContext(2)]
	internal static bool IsValueType() { }

	[Extension]
	internal static T[] ToArray(IEnumerable<T> sequence, int count) { }

	[Extension]
	internal static bool TryCopyTo(IEnumerable<T> sequence, T[] array, int arrayIndex) { }

	[Extension]
	internal static bool TryGetCount(IEnumerable<T> sequence, out int count) { }

	[Extension]
	internal static bool TryGetCount(IEnumerable sequence, out int count) { }

}

