namespace Core;

[DefaultMember("Item")]
public abstract class EnumViewDescriptions : EnumViewDescriptions, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private List<T> <List>k__BackingField; //Field offset: 0x0
	private readonly Dictionary<String, T> _dictionary; //Field offset: 0x0
	private readonly Dictionary<String, String> _guidById; //Field offset: 0x0

	protected int Count
	{
		 get { } //Length: 42
	}

	public T Item
	{
		 get { } //Length: 546
	}

	public private List<T> List
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected EnumViewDescriptions`1() { }

	protected int get_Count() { }

	public T get_Item(string guid) { }

	[CompilerGenerated]
	public List<T> get_List() { }

	public virtual IEnumerable<String> GetIds() { }

	[CompilerGenerated]
	private void set_List(List<T> value) { }

	public virtual bool TryGetGuidById(string id, out string guid) { }

	public virtual bool TryGetIdByGuid(string guid, out string id) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

