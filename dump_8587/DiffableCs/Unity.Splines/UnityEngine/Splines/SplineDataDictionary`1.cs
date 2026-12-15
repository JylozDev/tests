namespace UnityEngine.Splines;

[DefaultMember("Item")]
internal class SplineDataDictionary : IEnumerable<SplineDataKeyValuePair`1<T>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<SplineDataKeyValuePair`1<T>, String> <>9__2_0; //Field offset: 0x0
		public static Func<SplineDataKeyValuePair`1<T>, SplineData`1<T>> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <get_Keys>b__2_0(SplineDataKeyValuePair<T> x) { }

		internal SplineData<T> <get_Values>b__4_0(SplineDataKeyValuePair<T> x) { }

	}

	[SerializeField]
	private List<SplineDataKeyValuePair`1<T>> m_Data; //Field offset: 0x0

	public SplineData<T> Item
	{
		 get { } //Length: 177
		 set { } //Length: 365
	}

	public IEnumerable<String> Keys
	{
		 get { } //Length: 432
	}

	public IEnumerable<SplineData`1<T>> Values
	{
		 get { } //Length: 432
	}

	public SplineDataDictionary`1() { }

	public bool Contains(string key) { }

	private int FindIndex(string key) { }

	public SplineData<T> get_Item(string key) { }

	public IEnumerable<String> get_Keys() { }

	public IEnumerable<SplineData`1<T>> get_Values() { }

	public override IEnumerator<SplineDataKeyValuePair`1<T>> GetEnumerator() { }

	public SplineData<T> GetOrCreate(string key) { }

	public bool Remove(string key) { }

	public void RemoveEmpty() { }

	public void set_Item(string key, SplineData<T> value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(string key, out SplineData<T>& value) { }

}

