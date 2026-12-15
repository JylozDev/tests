namespace UnityEngine.UIElements;

internal class UITKTextHandle : TextHandle
{
	private static TextLib s_TextLib; //Field offset: 0x0
	internal static readonly float k_MinPadding; //Field offset: 0x8
	internal ATGTextEventHandler m_ATGTextEventHandler; //Field offset: 0xC8
	private List<ValueTuple`3<Int32, TagType, String>> m_Links; //Field offset: 0xD0
	internal Color atgHyperlinkColor; //Field offset: 0xD8
	private bool uvsAreGenerated; //Field offset: 0xE8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <LastPixelPerPoint>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<Single> <MeasuredWidth>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <RoundedWidth>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<Single> <ATGMeasuredWidth>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <ATGRoundedWidth>k__BackingField; //Field offset: 0x104
	internal TextEventHandler m_TextEventHandler; //Field offset: 0x108
	protected TextElement m_TextElement; //Field offset: 0x110

	internal Nullable<Single> ATGMeasuredWidth
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal float ATGRoundedWidth
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	public virtual bool IsPlaceholder
	{
		 get { } //Length: 62
	}

	internal float LastPixelPerPoint
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	private List<ValueTuple`3<Int32, TagType, String>> Links
	{
		private get { } //Length: 132
	}

	internal Nullable<Single> MeasuredWidth
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal float RoundedWidth
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	protected private TextLib textLib
	{
		private get { } //Length: 94
	}

	private static UITKTextHandle() { }

	public UITKTextHandle(TextElement te) { }

	public virtual void AddToPermanentCacheAndGenerateMesh() { }

	internal ValueTuple<TagType, String> ATGFindIntersectingLink(Vector2 point, out int linkID) { }

	internal ValueTuple<TagType, String> ATGFindIntersectingLink(Vector2 point) { }

	public void CacheTextGenerationInfo() { }

	private void ComputeNativeTextSize(in string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<Single> fontsize = null) { }

	public void ComputeSettingsAndUpdate() { }

	public Vector2 ComputeTextSize(in RenderedText textToMeasure, float width, float height, Nullable<Single> fontsize = null) { }

	public Vector2 ComputeTextSize(string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<Single> fontsize = null) { }

	[NullableContext(2)]
	internal bool ConvertUssToNativeTextGenerationSettings(string textToMeasure = null, Nullable<Single> fontsize = null) { }

	internal override bool ConvertUssToTextGenerationSettings(bool populateScreenRect, Nullable<Single> fontsize = null) { }

	internal void EnsureIsReadyForJobs() { }

	[CompilerGenerated]
	internal Nullable<Single> get_ATGMeasuredWidth() { }

	[CompilerGenerated]
	internal float get_ATGRoundedWidth() { }

	public virtual bool get_IsPlaceholder() { }

	[CompilerGenerated]
	internal float get_LastPixelPerPoint() { }

	private List<ValueTuple`3<Int32, TagType, String>> get_Links() { }

	[CompilerGenerated]
	internal Nullable<Single> get_MeasuredWidth() { }

	[CompilerGenerated]
	internal float get_RoundedWidth() { }

	protected private TextLib get_textLib() { }

	private TextAsset GetICUAsset() { }

	internal static TextAsset GetICUAssetStaticFalback() { }

	protected virtual float GetPixelsPerPoint() { }

	private TextOverflowMode GetTextOverflowMode() { }

	internal float GetVertexPadding(FontAsset fontAsset) { }

	public void HandleATag() { }

	public void HandleLinkAndATagCallbacks() { }

	public void HandleLinkTag() { }

	private ValueTuple<Boolean, Boolean> hasLinkAndHyperlink() { }

	public bool HasMissingGlyphs(NativeTextInfo textInfo, ref Dictionary<Int32, HashSet`1<UInt32>>& missingGlyphsPerFontAsset) { }

	protected private void InitTextLib() { }

	internal virtual bool IsAdvancedTextEnabledForElement() { }

	public bool IsElided() { }

	public void ProcessMeshInfos(NativeTextInfo textInfo, ref List<List`1<List`1<Int32>>>& textElementIndicesByMesh, ref List<Boolean>& hasMultipleColorsByMesh) { }

	internal void ReleaseResourcesIfPossible() { }

	public virtual void RemoveFromPermanentCacheATG() { }

	[CompilerGenerated]
	internal void set_ATGMeasuredWidth(Nullable<Single> value) { }

	[CompilerGenerated]
	internal void set_ATGRoundedWidth(float value) { }

	[CompilerGenerated]
	internal void set_LastPixelPerPoint(float value) { }

	[CompilerGenerated]
	internal void set_MeasuredWidth(Nullable<Single> value) { }

	[CompilerGenerated]
	internal void set_RoundedWidth(float value) { }

	public virtual void SetDirty() { }

	public void ShapeText() { }

	internal bool TextLibraryCanElide() { }

	internal void UpdateATGTextEventHandler() { }

	public void UpdateMesh() { }

	public ValueTuple<NativeTextInfo, Boolean> UpdateNative(bool generateNativeSettings = true) { }

}

