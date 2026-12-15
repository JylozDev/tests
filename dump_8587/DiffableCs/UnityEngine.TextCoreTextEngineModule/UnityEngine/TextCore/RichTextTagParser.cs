namespace UnityEngine.TextCore;

[Nullable(0)]
[NullableContext(1)]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal static class RichTextTagParser
{
	[Nullable(0)]
	public class ParseError : IEquatable<ParseError>
	{
		public readonly int position; //Field offset: 0x10
		public readonly string message; //Field offset: 0x18

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		internal ParseError(string message, int position) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ParseError other) { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal struct Segment
	{
		[Nullable(2)]
		public List<Tag> tags; //Field offset: 0x0
		public int start; //Field offset: 0x8
		public int end; //Field offset: 0xC

	}

	[Nullable(0)]
	[NullableContext(2)]
	public struct Tag
	{
		public TagType tagType; //Field offset: 0x0
		public bool isClosing; //Field offset: 0x4
		public int start; //Field offset: 0x8
		public int end; //Field offset: 0xC
		public TagValue value; //Field offset: 0x10
		public TagValue value2; //Field offset: 0x18
		public TagValue value3; //Field offset: 0x20
		public TagValue value4; //Field offset: 0x28
		public TagValue value5; //Field offset: 0x30
		public sbyte nestingLevel; //Field offset: 0x38

	}

	[NullableContext(0)]
	internal enum TagType : int
	{
		Hyperlink = 0,
		Align = 1,
		AllCaps = 2,
		Alpha = 3,
		Bold = 4,
		Br = 5,
		Color = 6,
		CSpace = 7,
		Font = 8,
		FontWeight = 9,
		Gradient = 10,
		Italic = 11,
		Indent = 12,
		LineHeight = 13,
		LineIndent = 14,
		Link = 15,
		Lowercase = 16,
		Margin = 17,
		MarginLeft = 18,
		MarginRight = 19,
		Mark = 20,
		Mspace = 21,
		NoBr = 22,
		NoParse = 23,
		Strikethrough = 24,
		Size = 25,
		SmallCaps = 26,
		Space = 27,
		Sprite = 28,
		Style = 29,
		Subscript = 30,
		Superscript = 31,
		Underline = 32,
		Uppercase = 33,
		VOffset = 34,
		Width = 35,
		Rotate = 36,
		Pos = 37,
		Material = 38,
		Page = 39,
		Action = 40,
		Cr = 41,
		Zwsp = 42,
		Zwj = 43,
		Nbsp = 44,
		Shy = 45,
		Unknown = 46,
	}

	[Nullable(0)]
	public class TagTypeInfo : IEquatable<TagTypeInfo>
	{
		public TagType TagType; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public TagValueType valueType; //Field offset: 0x20
		public TagUnitType unitType; //Field offset: 0x24

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		internal TagTypeInfo(TagType tagType, string name, TagValueType valueType = 0, TagUnitType unitType = 0) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TagTypeInfo other) { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	public enum TagUnitType : int
	{
		Unknown = 0,
		Pixels = 1,
		FontUnits = 2,
		Percentage = 3,
	}

	[Nullable(0)]
	[NullableContext(2)]
	public class TagValue : IEquatable<TagValue>
	{
		internal TagValueType type; //Field offset: 0x10
		internal TagUnitType unit; //Field offset: 0x14
		private string m_stringValue; //Field offset: 0x18
		private float m_numericalValue; //Field offset: 0x20
		private Color m_colorValue; //Field offset: 0x24
		private Vector4 m_vector4Value; //Field offset: 0x34
		private GlyphMetrics m_glyphMetricsValue; //Field offset: 0x44
		private bool m_boolValue; //Field offset: 0x58
		private Nullable<ValueID> m_ID; //Field offset: 0x5C

		internal bool BoolValue
		{
			internal get { } //Length: 101
		}

		internal Color ColorValue
		{
			internal get { } //Length: 113
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		internal GlyphMetrics GlyphMetricsValue
		{
			internal get { } //Length: 124
		}

		internal Nullable<ValueID> ID
		{
			internal get { } //Length: 7
		}

		internal float NumericalValue
		{
			internal get { } //Length: 102
		}

		internal string StringValue
		{
			internal get { } //Length: 101
		}

		internal Vector4 Vector4Value
		{
			internal get { } //Length: 113
		}

		internal TagValue(float value, TagUnitType tagUnitType = 0, Nullable<ValueID> id = null) { }

		internal TagValue(Color value, Nullable<ValueID> id = null) { }

		[NullableContext(1)]
		internal TagValue(string value, Nullable<ValueID> id = null) { }

		internal TagValue(Vector4 value, Nullable<ValueID> id = null) { }

		internal TagValue(GlyphMetrics value, Nullable<ValueID> id = null) { }

		internal TagValue(bool value, Nullable<ValueID> id = null) { }

		[CompilerGenerated]
		public override bool Equals(TagValue other) { }

		[CompilerGenerated]
		public virtual bool Equals(object obj) { }

		internal bool get_BoolValue() { }

		internal Color get_ColorValue() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		internal GlyphMetrics get_GlyphMetricsValue() { }

		internal Nullable<ValueID> get_ID() { }

		internal float get_NumericalValue() { }

		internal string get_StringValue() { }

		internal Vector4 get_Vector4Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(TagValue left, TagValue right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	public enum TagValueType : int
	{
		None = 0,
		NumericalValue = 1,
		StringValue = 2,
		ColorValue = 3,
		Vector4Value = 4,
		GlyphMetricsValue = 5,
		BoolValue = 6,
	}

	[NullableContext(0)]
	internal enum ValueID : int
	{
		Color = 0,
		Padding = 1,
		AssetID = 2,
		GlyphMetrics = 3,
		Scale = 4,
		Tint = 5,
		SpriteColor = 6,
		Gradient = 7,
	}

	internal static readonly Color32 k_HighlightColor; //Field offset: 0x0
	internal static readonly char k_PrivateArea; //Field offset: 0x4
	internal static Color s_AtgHyperlinkColor; //Field offset: 0x8
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static readonly Dictionary<String, IntPtr> s_FontAssetCache; //Field offset: 0x18
	internal static readonly Dictionary<String, SpriteAsset> s_SpriteAssetCache; //Field offset: 0x20
	internal static readonly Dictionary<String, IntPtr> s_GradientAssetCache; //Field offset: 0x28
	private static readonly ConcurrentDictionary<TagType, Byte> s_LoggedUnsupportedTagWarnings; //Field offset: 0x30
	internal static readonly TagTypeInfo[] TagsInfo; //Field offset: 0x38
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	private static readonly List<String> s_EmptyTagNameList; //Field offset: 0x40

	private static RichTextTagParser() { }

	private static int AddLink(TagType type, string value, List<ValueTuple`3<Int32, TagType, String>> links) { }

	internal static void ApplyStateToSegment(string input, List<Tag> tags, Segment[] segments) { }

	private static bool ContainsFontTag(string text) { }

	internal static bool ContainsGradientTag(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ContainsNobrTags(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ContainsSpriteTag(string text) { }

	internal static bool ContainsStyleTags(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void CreateTextGenerationSettingsArray(ref NativeTextGenerationSettings tgs, List<ValueTuple`3<Int32, TagType, String>> links, Color hyperlinkColor, float pixelsPerPoint, TextSettings textSettings) { }

	private static TextSpan CreateTextSpan(Segment segment, ref NativeTextGenerationSettings tgs, List<ValueTuple`3<Int32, TagType, String>> links, Color hyperlinkColor, float pixelsPerPoint) { }

	internal static List<Tag> FindTags(ref string inputStr, TextSettings textSettings, bool preprocessingOnly = false, List<ParseError> errors = null) { }

	internal static Segment[] GenerateSegments(string input, List<Tag> tags) { }

	[NullableContext(0)]
	private static ReadOnlySpan<Char> GetAttributeSpan(ReadOnlySpan<Char> attributeSection) { }

	internal static bool HasFontTags(string text, TextSettings textSettings, out List<String>& fontAssetNames) { }

	internal static bool HasGradientTags(string text, TextSettings textSettings, out List<String>& gradientAssetNames) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static bool HasSpriteTags(string text, TextSettings textSettings, out List<String>& spriteAssetNames) { }

	private static int HexCharToInt(char hex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool MayNeedParsing(string text) { }

	[NullableContext(0)]
	private static TagValue ParseAlphaAttribute(ReadOnlySpan<Char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParseColorAttribute(ReadOnlySpan<Char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParseHref(ReadOnlySpan<Char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParsePaddingAttribute(ReadOnlySpan<Char> value) { }

	[NullableContext(2)]
	private static bool ParseSpriteAttributes(ReadOnlySpan<Char> attributeSection, TextSettings textSettings, out char unicode, out TagValue spriteAssetValue, out TagValue glyphMetricsValue, out TagValue tintValue, out TagValue scaleValue, out TagValue colorValue, out string spriteAssetNameOut) { }

	[NullableContext(0)]
	private static TagUnitType ParseTagUnitType(ref ReadOnlySpan<Char>& attributeSection) { }

	internal static List<Tag> PickResultingTags(List<Tag> allTags, string input, int atPosition, List<Tag> applicableTags = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadFontAssetsFromTags(string text, TextSettings textSettings) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadGradientAssetsFromTags(string text, TextSettings textSettings) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadSpriteAssetsFromTags(string text, TextSettings textSettings) { }

	[NullableContext(0)]
	private static bool SpanToEnum(ReadOnlySpan<Char> tagCandidate, out TagType tagType, out string error, out ReadOnlySpan<Char>& attribute) { }

	[NullableContext(0)]
	private static bool tagMatch(ReadOnlySpan<Char> tagCandidate, string tagName) { }

	[NullableContext(0)]
	private static bool TryGetSimpleHref(ReadOnlySpan<Char> attributeSection, out string hrefValue) { }

}

