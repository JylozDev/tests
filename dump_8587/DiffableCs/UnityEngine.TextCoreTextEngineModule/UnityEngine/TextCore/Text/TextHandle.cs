namespace UnityEngine.TextCore.Text;

[DebuggerDisplay("{settings.text}")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule", "UnityEditor.QuickSearchModule"})]
internal class TextHandle
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TextGenerationSettings> <>9__3_0; //Field offset: 0x8
		public static Func<TextGenerator> <>9__3_1; //Field offset: 0x10
		public static Func<TextInfo> <>9__3_2; //Field offset: 0x18
		public static Func<TextGenerationSettings> <>9__6_0; //Field offset: 0x20
		public static Func<TextGenerator> <>9__9_0; //Field offset: 0x28
		public static Func<TextInfo> <>9__12_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal TextGenerator <get_generators>b__9_0() { }

		internal TextGenerationSettings <get_settingsArray>b__6_0() { }

		internal TextInfo <get_textInfosCommon>b__12_0() { }

		internal TextGenerationSettings <InitThreadArrays>b__3_0() { }

		internal TextGenerator <InitThreadArrays>b__3_1() { }

		internal TextInfo <InitThreadArrays>b__3_2() { }

	}

	[Flags]
	internal enum TextHandleFlags : int
	{
		IsCachedPermanentTextCore = 2,
		IsCachedPermanentATG = 4,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandleTemporaryCache s_TemporaryCache; //Field offset: 0x0
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandlePermanentCache s_PermanentCache; //Field offset: 0x8
	private static TextGenerationSettings[] s_Settings; //Field offset: 0x10
	private static TextGenerator[] s_Generators; //Field offset: 0x18
	private static TextInfo[] s_TextInfosCommon; //Field offset: 0x20
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal NativeTextGenerationSettings nativeSettings; //Field offset: 0x10
	protected Vector2 pixelPreferedSize; //Field offset: 0x80
	private Rect m_ScreenRect; //Field offset: 0x88
	private float m_LineHeightDefault; //Field offset: 0x98
	private bool m_IsPlaceholder; //Field offset: 0x9C
	protected bool m_IsElided; //Field offset: 0x9D
	private int m_CreateGenerationIteration; //Field offset: 0xA0
	private IntPtr m_TextGenerationInfo; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private LinkedListNode<TextCacheEntry> <TextInfoNode>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <IsCachedTemporary>k__BackingField; //Field offset: 0xB8
	 TextHandleFlags m_TextHandleFlags; //Field offset: 0xBC
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal int m_PreviousGenerationSettingsHash; //Field offset: 0xC0
	protected bool isDirty; //Field offset: 0xC4

	internal int characterCount
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 111
	}

	private static TextGenerator generator
	{
		private get { } //Length: 519
	}

	internal static TextGenerator[] generators
	{
		internal get { } //Length: 455
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	protected private bool IsCachedPermanent
	{
		private get { } //Length: 11
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool IsCachedPermanentATG
	{
		internal get { } //Length: 138
		internal set { } //Length: 31
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool IsCachedPermanentTextCore
	{
		internal get { } //Length: 458
		internal set { } //Length: 31
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool IsCachedTemporary
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public override bool IsPlaceholder
	{
		 get { } //Length: 8
	}

	internal Vector2 preferredSize
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 80
	}

	internal static TextGenerationSettings settings
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 519
	}

	internal static TextGenerationSettings[] settingsArray
	{
		internal get { } //Length: 455
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal IntPtr textGenerationInfo
	{
		internal get { } //Length: 214
		internal set { } //Length: 197
	}

	internal TextInfo textInfo
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 195
	}

	internal static TextInfo textInfoCommon
	{
		internal get { } //Length: 519
	}

	internal LinkedListNode<TextCacheEntry> TextInfoNode
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal static TextInfo[] textInfosCommon
	{
		internal get { } //Length: 455
	}

	internal bool useAdvancedText
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		internal get { } //Length: 20
	}

	private static TextHandle() { }

	public TextHandle() { }

	public void AddTextInfoToTemporaryCache(int hashCode) { }

	public override void AddToPermanentCacheAndGenerateMesh() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float ConvertPixelUnitsToTextCoreRelativeUnits(float fontSize, FontAsset fontAsset) { }

	protected virtual void Finalize() { }

	public int FindIntersectingLink(Vector3 position, bool inverseYAxis = true) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal int get_characterCount() { }

	private static TextGenerator get_generator() { }

	internal static TextGenerator[] get_generators() { }

	protected private bool get_IsCachedPermanent() { }

	internal bool get_IsCachedPermanentATG() { }

	internal bool get_IsCachedPermanentTextCore() { }

	[CompilerGenerated]
	internal bool get_IsCachedTemporary() { }

	public override bool get_IsPlaceholder() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Vector2 get_preferredSize() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static TextGenerationSettings get_settings() { }

	internal static TextGenerationSettings[] get_settingsArray() { }

	internal IntPtr get_textGenerationInfo() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo get_textInfo() { }

	internal static TextInfo get_textInfoCommon() { }

	[CompilerGenerated]
	internal LinkedListNode<TextCacheEntry> get_TextInfoNode() { }

	internal static TextInfo[] get_textInfosCommon() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool get_useAdvancedText() { }

	public float GetCharacterHeightFromIndex(int index) { }

	public int GetCorrespondingStringIndex(int index) { }

	public int GetCursorIndexFromPosition(Vector2 position, bool inverseYAxis = true) { }

	public override Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, bool inverseYAxis = true) { }

	public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, bool useXAdvance = false, bool inverseYAxis = true) { }

	public int GetEndOfPreviousWord(int currentIndex) { }

	public int GetFirstCharacterIndexOnLine(int currentIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Rect[] GetHighlightRectangles(int cursorIndex, int selectIndex) { }

	public int GetLastCharacterIndexOnLine(int currentIndex) { }

	public float GetLineHeight(int lineNumber) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal static float GetLineHeightDefault(TextGenerationSettings settings) { }

	public float GetLineHeightFromCharacterIndex(int index) { }

	public LineInfo GetLineInfoFromCharacterIndex(int index) { }

	public int GetLineNumber(int index) { }

	protected override float GetPixelsPerPoint() { }

	public int GetStartOfNextWord(int currentIndex) { }

	public int IndexOf(char value, int startIndex) { }

	private static void InitArray(ref T[] array, Func<T> createInstance) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static void InitThreadArrays() { }

	internal override bool IsAdvancedTextEnabledForElement() { }

	public bool IsDirty(int hashCode) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal bool IsMainDirectionRTL() { }

	public int LastIndexOf(char value, int startIndex) { }

	public int LineDownCharacterPosition(int originalLogicalPos) { }

	public int LineUpCharacterPosition(int originalLogicalPos) { }

	public int NextCodePointIndex(int currentIndex) { }

	protected float PixelsToPoints(float pixel) { }

	protected Vector2 PixelsToPoints(Vector2 pixel) { }

	protected Vector2 PointsToPixels(Vector2 point) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool PrepareFontAsset() { }

	public int PreviousCodePointIndex(int currentIndex) { }

	public void RemoveFromPermanentCache() { }

	public override void RemoveFromPermanentCacheATG() { }

	public void RemoveFromPermanentCacheTextCore() { }

	public void RemoveFromTemporaryCache() { }

	public void SelectCurrentParagraph(ref int cursorIndex, ref int selectIndex) { }

	public void SelectCurrentWord(int index, ref int cursorIndex, ref int selectIndex) { }

	public void SelectToEndOfParagraph(ref int cursorIndex) { }

	public void SelectToNextParagraph(ref int cursorIndex) { }

	public void SelectToPreviousParagraph(ref int cursorIndex) { }

	public void SelectToStartOfParagraph(ref int cursorIndex) { }

	internal void set_IsCachedPermanentATG(bool value) { }

	internal void set_IsCachedPermanentTextCore(bool value) { }

	[CompilerGenerated]
	internal void set_IsCachedTemporary(bool value) { }

	internal void set_textGenerationInfo(IntPtr value) { }

	[CompilerGenerated]
	internal void set_TextInfoNode(LinkedListNode<TextCacheEntry> value) { }

	public override void SetDirty() { }

	public string Substring(int startIndex, int length) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo Update() { }

	public static void UpdateCurrentFrame() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal void UpdatePreferredSize() { }

	protected void UpdatePreferredValues(TextGenerationSettings tgs) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo UpdateWithHash(int hashCode) { }

}

