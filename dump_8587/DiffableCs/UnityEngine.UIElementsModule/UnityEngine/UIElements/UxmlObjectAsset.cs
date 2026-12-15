namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UxmlObjectAsset : UxmlAsset
{
	[SerializeField]
	private int m_ParentId; //Field offset: 0x58
	[SerializeField]
	private bool m_IsField; //Field offset: 0x5C

	public bool isField
	{
		 get { } //Length: 5
	}

	public int parentId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public UxmlObjectAsset(string fullTypeNameOrFieldName, bool isField, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal virtual bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public bool get_isField() { }

	public int get_parentId() { }

	public virtual bool HasParent() { }

	public void set_parentId(int value) { }

	public virtual string ToString() { }

}

