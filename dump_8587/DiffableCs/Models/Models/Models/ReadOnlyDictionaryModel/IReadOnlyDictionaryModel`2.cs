namespace Models.Models.ReadOnlyDictionaryModel;

public interface IReadOnlyDictionaryModel : IReadOnlyDictionary<TDescription, TModel>, IEnumerable<KeyValuePair`2<TDescription, TModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TDescription, TModel>>
{

	public KeyCollection<TDescription, TModel> Keys
	{
		 get { } //Length: 0
	}

	public ValueCollection<TDescription, TModel> Values
	{
		 get { } //Length: 0
	}

	public KeyCollection<TDescription, TModel> get_Keys() { }

	public ValueCollection<TDescription, TModel> get_Values() { }

	public Enumerator<TDescription, TModel> GetEnumerator() { }

}

