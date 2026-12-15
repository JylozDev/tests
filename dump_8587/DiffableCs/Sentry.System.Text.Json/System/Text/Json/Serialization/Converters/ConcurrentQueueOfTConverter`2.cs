namespace System.Text.Json.Serialization.Converters;

internal sealed class ConcurrentQueueOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public ConcurrentQueueOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	internal virtual bool get_CanPopulate() { }

}

