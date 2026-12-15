namespace Core;

[DefaultMember("Item")]
public abstract class ViewDescriptions : ScriptableObject, ISerializationCallbackReceiver, IEnumerable<TValue>, IEnumerable
{
	[CompilerGenerated]
	[SerializeField]
	private List<TValue> <List>k__BackingField; //Field offset: 0x0
	protected readonly Dictionary<String, TValue> _dictionary; //Field offset: 0x0

	protected int Count
	{
		 get { } //Length: 45
	}

	public TValue Item
	{
		 get { } //Length: 639
	}

	public TValue Item
	{
		 get { } //Length: 549
	}

	public private List<TValue> List
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected ViewDescriptions`2() { }

	protected override void AfterDeserialize() { }

	public bool Contains(TKey description) { }

	protected int get_Count() { }

	public TValue get_Item(TKey description) { }

	public TValue get_Item(string id) { }

	[CompilerGenerated]
	public List<TValue> get_List() { }

	public Enumerator<TValue> GetEnumerator() { }

	[CompilerGenerated]
	private void set_List(List<TValue> value) { }

	private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

