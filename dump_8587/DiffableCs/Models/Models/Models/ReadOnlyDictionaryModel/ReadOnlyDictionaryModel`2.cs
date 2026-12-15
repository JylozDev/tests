namespace Models.Models.ReadOnlyDictionaryModel;

[DefaultMember("Item")]
public class ReadOnlyDictionaryModel : IReadOnlyDictionaryModel<TDescription, TModel>, IReadOnlyDictionary<TDescription, TModel>, IEnumerable<KeyValuePair`2<TDescription, TModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TDescription, TModel>>
{
	protected readonly Dictionary<TDescription, TModel> _models; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 45
	}

	public override TModel Item
	{
		 get { } //Length: 45
	}

	public override KeyCollection<TDescription, TModel> Keys
	{
		 get { } //Length: 45
	}

	private override IEnumerable<TDescription> System.Collections.Generic.IReadOnlyDictionary<TDescription,TModel>.Keys
	{
		private get { } //Length: 63
	}

	private override IEnumerable<TModel> System.Collections.Generic.IReadOnlyDictionary<TDescription,TModel>.Values
	{
		private get { } //Length: 63
	}

	public override ValueCollection<TDescription, TModel> Values
	{
		 get { } //Length: 45
	}

	protected ReadOnlyDictionaryModel`2(ReadOnlyEnum<TDescription> descriptions, Func<TDescription, TModel> build) { }

	public override bool ContainsKey(TDescription key) { }

	public override int get_Count() { }

	public override TModel get_Item(TDescription key) { }

	public override KeyCollection<TDescription, TModel> get_Keys() { }

	public override ValueCollection<TDescription, TModel> get_Values() { }

	public override Enumerator<TDescription, TModel> GetEnumerator() { }

	private override IEnumerator<KeyValuePair`2<TDescription, TModel>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TDescription,TModel>>.GetEnumerator() { }

	private override IEnumerable<TDescription> System.Collections.Generic.IReadOnlyDictionary<TDescription,TModel>.get_Keys() { }

	private override IEnumerable<TModel> System.Collections.Generic.IReadOnlyDictionary<TDescription,TModel>.get_Values() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TDescription key, out TModel value) { }

}

