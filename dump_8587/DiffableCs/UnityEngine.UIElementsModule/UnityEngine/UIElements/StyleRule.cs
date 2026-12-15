namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleRule
{
	[SerializeField]
	private StyleComplexSelector[] m_ComplexSelectors; //Field offset: 0x10
	[SerializeField]
	private StyleProperty[] m_Properties; //Field offset: 0x18
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int line; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private StyleSheet <styleSheet>k__BackingField; //Field offset: 0x28
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int customPropertiesCount; //Field offset: 0x30

	public StyleComplexSelector[] complexSelectors
	{
		 get { } //Length: 5
	}

	public StyleProperty[] properties
	{
		 get { } //Length: 5
	}

	internal StyleSheet styleSheet
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal StyleRule(StyleSheet styleSheet) { }

	public StyleProperty AddProperty(string propertyName) { }

	public StyleComplexSelector AddSelector(string selectorStr) { }

	public StyleComplexSelector[] get_complexSelectors() { }

	public StyleProperty[] get_properties() { }

	[CompilerGenerated]
	internal StyleSheet get_styleSheet() { }

	[CompilerGenerated]
	internal void set_styleSheet(StyleSheet value) { }

	public bool TryAddSelector(string selectorStr, out StyleComplexSelector selector, out string error) { }

}

