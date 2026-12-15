namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal abstract class UxmlAsset : IUxmlAttributes
{
	public const string NullNodeType = "null"; //Field offset: 0x0
	[SerializeField]
	private string m_FullTypeName; //Field offset: 0x10
	[SerializeField]
	private UxmlNamespaceDefinition m_XmlNamespace; //Field offset: 0x18
	[SerializeField]
	private int m_Id; //Field offset: 0x28
	[HideInInspector]
	[SerializeReference]
	private UxmlAsset m_Parent; //Field offset: 0x30
	[SerializeReference]
	private List<UxmlAsset> m_Children; //Field offset: 0x38
	[SerializeField]
	private VisualTreeAsset m_VisualTreeAsset; //Field offset: 0x40
	[SerializeField]
	private List<UxmlNamespaceDefinition> m_NamespaceDefinitions; //Field offset: 0x48
	[SerializeField]
	protected List<UxmlProperty> m_Properties; //Field offset: 0x50

	public int childCount
	{
		 get { } //Length: 61
	}

	public string fullTypeName
	{
		 get { } //Length: 5
	}

	public int id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool isRoot
	{
		 get { } //Length: 177
	}

	public UxmlAsset Item
	{
		 get { } //Length: 81
	}

	public List<UxmlNamespaceDefinition> namespaceDefinitions
	{
		 get { } //Length: 123
	}

	public UxmlAsset parentAsset
	{
		 get { } //Length: 5
	}

	internal VisualTreeAsset visualTreeAsset
	{
		internal get { } //Length: 5
	}

	public UxmlAsset(string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal abstract bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public void Add(UxmlAsset asset) { }

	public int get_childCount() { }

	public string get_fullTypeName() { }

	public int get_id() { }

	public bool get_isRoot() { }

	public UxmlAsset get_Item(int index) { }

	public List<UxmlNamespaceDefinition> get_namespaceDefinitions() { }

	public UxmlAsset get_parentAsset() { }

	internal VisualTreeAsset get_visualTreeAsset() { }

	public void GetChildrenUxmlObjectAssets(List<UxmlObjectAsset> children) { }

	public UxmlObjectAsset GetField(string fieldName) { }

	public override bool HasParent() { }

	public int IndexOf(UxmlAsset asset) { }

	public void Insert(int index, UxmlAsset asset) { }

	private void InsertInChildren(int index, UxmlAsset asset) { }

	public bool IsAncestorOf(UxmlAsset other) { }

	override void OnVisualTreeAssetChanged(VisualTreeAsset previousVta, VisualTreeAsset newVta) { }

	public void RemoveAttribute(string attributeName) { }

	private void RemoveFromChildren(UxmlAsset child) { }

	private void RemoveFromChildren(int index) { }

	public void set_id(int value) { }

	public void SetAttribute(string name, string value) { }

	private void SetOrAddProperty(string propertyName, string propertyValue) { }

	private void SetParent(UxmlAsset parent) { }

	internal void SetVisualTreeAsset(VisualTreeAsset vta) { }

	internal void SetVisualTreeAssetWithOutNotify(VisualTreeAsset vta) { }

	public virtual string ToString() { }

	public override bool TryGetAttributeValue(string propertyName, out string value) { }

}

