namespace UnityEngine.UIElements;

[HelpURL("UIE-USS")]
public class StyleSheet : ScriptableObject
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct ImportStruct
	{
		public StyleSheet styleSheet; //Field offset: 0x0
		public String[] mediaQueries; //Field offset: 0x8

	}

	public enum OrderedSelectorType : int
	{
		None = -1,
		Name = 0,
		Type = 1,
		Class = 2,
		Length = 3,
	}

	[Flags]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public enum RebuildOptions : int
	{
		None = 0,
		Synchronous = 1,
	}

	private bool m_RequiresRebuild; //Field offset: 0x18
	[SerializeField]
	private bool m_ImportedWithErrors; //Field offset: 0x19
	[SerializeField]
	private bool m_ImportedWithWarnings; //Field offset: 0x1A
	[SerializeField]
	private StyleRule[] m_Rules; //Field offset: 0x20
	[SerializeField]
	internal Single[] floats; //Field offset: 0x28
	[SerializeField]
	internal Dimension[] dimensions; //Field offset: 0x30
	[SerializeField]
	internal Color[] colors; //Field offset: 0x38
	[SerializeField]
	internal String[] strings; //Field offset: 0x40
	[SerializeField]
	internal Object[] assets; //Field offset: 0x48
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ImportStruct[] imports; //Field offset: 0x50
	[SerializeField]
	private List<StyleSheet> m_FlattenedImportedStyleSheets; //Field offset: 0x58
	[SerializeField]
	private int m_ContentHash; //Field offset: 0x60
	[SerializeField]
	internal ScalableImage[] scalableImages; //Field offset: 0x68
	internal Dictionary<String, StyleComplexSelector>[] m_Tables; //Field offset: 0x70
	internal int nonEmptyTablesMask; //Field offset: 0x78
	internal StyleComplexSelector firstRootSelector; //Field offset: 0x80
	internal StyleComplexSelector firstWildCardSelector; //Field offset: 0x88
	private bool m_IsDefaultStyleSheet; //Field offset: 0x90

	public int contentHash
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	internal List<StyleSheet> flattenedRecursiveImports
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 5
	}

	public internal bool importedWithErrors
	{
		 get { } //Length: 7
		internal set { } //Length: 4
	}

	public internal bool importedWithWarnings
	{
		 get { } //Length: 7
		internal set { } //Length: 4
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool isDefaultStyleSheet
	{
		internal get { } //Length: 10
		internal set { } //Length: 287
	}

	internal StyleRule[] rules
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 5
	}

	internal Dictionary<String, StyleComplexSelector>[] tables
	{
		internal get { } //Length: 712
	}

	public StyleSheet() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule AddRule() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule AddRule(string selector) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule AddRuleAtIndex(int index) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule AddRuleAtIndex(int index, string selector) { }

	internal int AddValue(Color value) { }

	internal int AddValue(Dimension value) { }

	internal int AddValue(string value) { }

	internal int AddValue(StyleValueFunction function) { }

	internal int AddValue(StyleValueKeyword keyword) { }

	internal int AddValue(object value) { }

	internal int AddValue(Enum value) { }

	internal int AddValue(ScalableImage value) { }

	internal int AddValue(float value) { }

	private int AddValueToArray(ref T[] array, T value) { }

	private T CheckAccess(T[] list, StyleValueType type, StyleValueHandle handle) { }

	internal void FlattenImportedStyleSheetsRecursive() { }

	private void FlattenImportedStyleSheetsRecursive(StyleSheet sheet) { }

	public int get_contentHash() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<StyleSheet> get_flattenedRecursiveImports() { }

	public bool get_importedWithErrors() { }

	public bool get_importedWithWarnings() { }

	internal bool get_isDefaultStyleSheet() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule[] get_rules() { }

	internal Dictionary<String, StyleComplexSelector>[] get_tables() { }

	private int InsertValueInArray(ref T[] array, int index, T value) { }

	private void MarkAsChanged() { }

	internal override void OnEnable() { }

	internal Angle ReadAngle(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal object ReadAssetReference(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Color ReadColor(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Dimension ReadDimension(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TEnum ReadEnum(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadEnum(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal float ReadFloat(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueFunction ReadFunction(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadFunctionName(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueKeyword ReadKeyword(StyleValueHandle handle) { }

	internal Length ReadLength(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadMissingAssetReferenceUrl(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadResourcePath(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ScalableImage ReadScalableImage(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadString(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StylePropertyName ReadStylePropertyName(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TimeValue ReadTimeValue(StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadVariable(StyleValueHandle handle) { }

	internal void RebuildIfNecessary() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool RemoveRule(StyleRule rule) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RemoveRule(int ruleIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RequestRebuild(RebuildOptions options = 0) { }

	public void set_contentHash(int value) { }

	internal void set_importedWithErrors(bool value) { }

	internal void set_importedWithWarnings(bool value) { }

	internal void set_isDefaultStyleSheet(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetRules(StyleRule[] newRules) { }

	internal void SetupReferences() { }

	private bool TryCheckAccess(T[] list, StyleValueType type, StyleValueHandle handle, out T value) { }

	internal bool TryReadAngle(StyleValueHandle handle, out Angle value) { }

	internal bool TryReadAssetReference(StyleValueHandle handle, out object value) { }

	internal bool TryReadColor(StyleValueHandle handle, out Color value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadDimension(StyleValueHandle handle, out Dimension value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out TEnum value) { }

	internal bool TryReadEnum(StyleValueHandle handle, out string value) { }

	internal bool TryReadFloat(StyleValueHandle handle, out float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadFunction(StyleValueHandle handle, out StyleValueFunction value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadKeyword(StyleValueHandle handle, out StyleValueKeyword value) { }

	internal bool TryReadLength(StyleValueHandle handle, out Length value) { }

	internal bool TryReadMissingAssetReferenceUrl(StyleValueHandle handle, out string value) { }

	internal bool TryReadResourcePath(StyleValueHandle handle, out string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryReadScalableImage(StyleValueHandle handle, out ScalableImage value) { }

	internal bool TryReadString(StyleValueHandle handle, out string value) { }

	internal bool TryReadStylePropertyName(StyleValueHandle handle, out StylePropertyName value) { }

	internal bool TryReadTimeValue(StyleValueHandle handle, out TimeValue value) { }

	internal bool TryReadVariable(StyleValueHandle handle, out string value) { }

	internal void WriteAngle(ref StyleValueHandle handle, Angle value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteAssetReference(ref StyleValueHandle handle, object value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteColor(ref StyleValueHandle handle, Color color) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteCommaSeparator(ref StyleValueHandle handle) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteDimension(ref StyleValueHandle handle, Dimension dimension) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteEnum(ref StyleValueHandle handle, TEnum value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteEnumAsString(ref StyleValueHandle handle, string valueStr) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteFloat(ref StyleValueHandle handle, float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteFunction(ref StyleValueHandle handle, StyleValueFunction function) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteKeyword(ref StyleValueHandle handle, StyleValueKeyword value) { }

	internal void WriteLength(ref StyleValueHandle handle, Length value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteMissingAssetReferenceUrl(ref StyleValueHandle handle, string assetReference) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteResourcePath(ref StyleValueHandle handle, string resourcePath) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteScalableImage(ref StyleValueHandle handle, ScalableImage scalableImage) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteString(ref StyleValueHandle handle, string value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteStylePropertyName(ref StyleValueHandle handle, StylePropertyName propertyName) { }

	internal void WriteTimeValue(ref StyleValueHandle handle, TimeValue value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void WriteVariable(ref StyleValueHandle handle, string variableName) { }

}

