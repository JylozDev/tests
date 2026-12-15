namespace System.Text.Json.Serialization.Converters;

internal sealed class ConcurrentStackOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public ConcurrentStackOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	internal virtual bool get_CanPopulate() { }

}

