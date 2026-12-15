namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleProperty
{
	[SerializeField]
	private StylePropertyId m_Id; //Field offset: 0x10
	[SerializeField]
	private string m_CustomName; //Field offset: 0x18
	[SerializeField]
	private int m_Line; //Field offset: 0x20
	[SerializeField]
	private StyleValueHandle[] m_Values; //Field offset: 0x28
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool requireVariableResolve; //Field offset: 0x30

	internal int handleCount
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 14
	}

	internal StylePropertyId id
	{
		internal get { } //Length: 95
	}

	internal bool isCustomProperty
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	public internal string name
	{
		 get { } //Length: 188
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 341
	}

	public internal StyleValueHandle[] values
	{
		 get { } //Length: 7
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 13
	}

	internal StyleProperty() { }

	internal void CacheId(string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static float ConvertDimensionToFilterFloat(Dimension dim) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int get_handleCount() { }

	internal StylePropertyId get_id() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool get_isCustomProperty() { }

	public string get_name() { }

	public StyleValueHandle[] get_values() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_name(string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_values(StyleValueHandle[] value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static FilterFunctionType ToFilterFunctionType(StyleValueFunction function) { }

	public bool TryGetMaterialDefinition(StyleSheet styleSheet, out MaterialDefinition value) { }

}

