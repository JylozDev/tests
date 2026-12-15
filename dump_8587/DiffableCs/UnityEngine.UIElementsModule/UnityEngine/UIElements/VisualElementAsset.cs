namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class VisualElementAsset : UxmlAsset
{
	internal const string k_LostInlineStyles = "VisualElementAsset previously had inline styles that were lost."; //Field offset: 0x0
	[SerializeField]
	private int m_RuleIndex; //Field offset: 0x58
	[SerializeField]
	private String[] m_Classes; //Field offset: 0x60
	[SerializeField]
	private List<String> m_StylesheetPaths; //Field offset: 0x68
	[SerializeField]
	private List<StyleSheet> m_Stylesheets; //Field offset: 0x70
	[SerializeReference]
	private UxmlSerializedData m_SerializedData; //Field offset: 0x78
	[SerializeField]
	private bool m_SkipClone; //Field offset: 0x80

	public String[] classes
	{
		 get { } //Length: 5
	}

	public bool hasStylesheetPaths
	{
		 get { } //Length: 9
	}

	public bool hasStylesheets
	{
		 get { } //Length: 9
	}

	public int ruleIndex
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public UxmlSerializedData serializedData
	{
		 get { } //Length: 5
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool skipClone
	{
		internal get { } //Length: 8
	}

	public List<String> stylesheetPaths
	{
		 get { } //Length: 123
	}

	public List<StyleSheet> stylesheets
	{
		 get { } //Length: 123
	}

	public VisualElementAsset(string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal virtual bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public String[] get_classes() { }

	public bool get_hasStylesheetPaths() { }

	public bool get_hasStylesheets() { }

	public int get_ruleIndex() { }

	public UxmlSerializedData get_serializedData() { }

	internal bool get_skipClone() { }

	public List<String> get_stylesheetPaths() { }

	public List<StyleSheet> get_stylesheets() { }

	private static bool IdsPathMatchesAttributeOverrideIdsPath(List<Int32> idsPath, List<Int32> attributeOverrideIdsPath, int templateId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal override VisualElement Instantiate(CreationContext cc) { }

	virtual void OnVisualTreeAssetChanged(VisualTreeAsset previousVta, VisualTreeAsset newVta) { }

	public void set_ruleIndex(int value) { }

	public virtual string ToString() { }

}

