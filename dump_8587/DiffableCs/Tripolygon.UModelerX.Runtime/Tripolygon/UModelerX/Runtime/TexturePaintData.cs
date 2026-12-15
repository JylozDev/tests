namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintData : ScriptableObject, ISerializationCallbackReceiver, INotifyPropertyChanged, IServiceProvider, IEditorObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TexturePaintLayer, Int32> <>9__64_0; //Field offset: 0x8
		public static Func<TexturePaintProperty, Boolean> <>9__318_0; //Field offset: 0x10
		public static Func<TexturePaintProperty, Boolean> <>9__381_0; //Field offset: 0x18
		public static Func<TexturePaintProperty, Boolean> <>9__382_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <ClearLayer>b__382_0(TexturePaintProperty item) { }

		internal int <GetOrderedLayerIds>b__64_0(TexturePaintLayer item) { }

		internal bool <TestBrush>b__318_0(TexturePaintProperty item) { }

		internal bool <TextureDilation>b__381_0(TexturePaintProperty item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass427_0
	{
		public TexturePaintData <>4__this; //Field offset: 0x10
		public Dictionary<Int32, Int32> oldHistroyToNewPosition; //Field offset: 0x18
		public Predicate<ICommand> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass427_0() { }

		internal void <ConvertOldCommands>b__0() { }

		internal bool <ConvertOldCommands>b__1(ICommand command) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass445_0
	{
		public int layerId; //Field offset: 0x10

		public <>c__DisplayClass445_0() { }

		internal bool <GetLayer>b__0(TexturePaintLayer layer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass453_0
	{
		public int newLayerId; //Field offset: 0x10

		public <>c__DisplayClass453_0() { }

		internal bool <GenerateNewLayerID>b__0(TexturePaintLayer item) { }

	}

	[CompilerGenerated]
	private sealed class <GetLayers>d__338 : IEnumerable<TexturePaintLayer>, IEnumerable, IEnumerator<TexturePaintLayer>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private TexturePaintLayer <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private TexturePaintLayer layer; //Field offset: 0x28
		public TexturePaintLayer <>3__layer; //Field offset: 0x30
		public TexturePaintData <>4__this; //Field offset: 0x38
		private IEnumerator<TexturePaintLayer> <>7__wrap1; //Field offset: 0x40
		private TexturePaintLayer <item>5__3; //Field offset: 0x48
		private IEnumerator<TexturePaintLayer> <>7__wrap3; //Field offset: 0x50

		private override TexturePaintLayer System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.TexturePaintLayer>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetLayers>d__338(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TexturePaintLayer> System.Collections.Generic.IEnumerable<Tripolygon.UModelerX.Runtime.TexturePaintLayer>.GetEnumerator() { }

		[DebuggerHidden]
		private override TexturePaintLayer System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.TexturePaintLayer>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal class BrushSettings
	{
		internal class Builder
		{
			private readonly BrushSettings _settings; //Field offset: 0x10

			public Builder() { }

			public BrushSettings Build() { }

			public Builder SetBrushShape(BrushShape shape) { }

			public Builder SetCameraDirection(Vector3 direction) { }

			public Builder SetCameraPosition(Vector3 position) { }

			public Builder SetCameraUp(Vector3 up) { }

			public Builder SetFrontOnly(bool frontOnly) { }

			public Builder SetHardness(float hardness) { }

			public Builder SetIso(bool iso) { }

			public Builder SetTextureSpace(bool textureSpace) { }

		}

		[CompilerGenerated]
		private BrushShape <BrushShape>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private float <Hardness>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private Vector3 <CameraPosition>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private Vector3 <CameraDirection>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private Vector3 <CameraUp>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private bool <TextureSpace>k__BackingField; //Field offset: 0x3C
		[CompilerGenerated]
		private bool <Iso>k__BackingField; //Field offset: 0x3D
		[CompilerGenerated]
		private bool <FrontOnly>k__BackingField; //Field offset: 0x3E

		public private BrushShape BrushShape
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private Vector3 CameraDirection
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public private Vector3 CameraPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public private Vector3 CameraUp
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public private bool FrontOnly
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private float Hardness
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private bool Iso
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private bool TextureSpace
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public BrushSettings() { }

		[CompilerGenerated]
		public BrushShape get_BrushShape() { }

		[CompilerGenerated]
		public Vector3 get_CameraDirection() { }

		[CompilerGenerated]
		public Vector3 get_CameraPosition() { }

		[CompilerGenerated]
		public Vector3 get_CameraUp() { }

		[CompilerGenerated]
		public bool get_FrontOnly() { }

		[CompilerGenerated]
		public float get_Hardness() { }

		[CompilerGenerated]
		public bool get_Iso() { }

		[CompilerGenerated]
		public bool get_TextureSpace() { }

		[CompilerGenerated]
		private void set_BrushShape(BrushShape value) { }

		[CompilerGenerated]
		private void set_CameraDirection(Vector3 value) { }

		[CompilerGenerated]
		private void set_CameraPosition(Vector3 value) { }

		[CompilerGenerated]
		private void set_CameraUp(Vector3 value) { }

		[CompilerGenerated]
		private void set_FrontOnly(bool value) { }

		[CompilerGenerated]
		private void set_Hardness(float value) { }

		[CompilerGenerated]
		private void set_Iso(bool value) { }

		[CompilerGenerated]
		private void set_TextureSpace(bool value) { }

	}

	private enum Command : int
	{
		AddLayer = 0,
		RemoveLayer = 1,
		CreateMask = 2,
		RemoveMask = 3,
		AddChannel = 4,
		RemoveChannel = 5,
		Snapshot = 6,
		ClearColor = 7,
		DrawBrush = 8,
		EraseBrush = 9,
		DrawBrush2D = 10,
		EraseBrush2D = 11,
		DrawDecal = 12,
		DrawDecal2D = 13,
		FillPolygon = 14,
		Nop = 15,
		ChageLayerGroupAndOrder = 16,
		DuplicateLayer = 17,
		MergeGroup = 18,
		SetResolution = 19,
		ChangeResolution = 20,
		TextureDilation = 21,
		Draw2Texture = 22,
		ClearLayer = 23,
	}

	private class History
	{
		public Command command; //Field offset: 0x10
		public Color color; //Field offset: 0x14
		public int layerid; //Field offset: 0x24
		public string layername; //Field offset: 0x28
		public string channel; //Field offset: 0x30
		public Type layertype; //Field offset: 0x38
		public Vector3 cameraposition; //Field offset: 0x3C
		public Vector3 cameradirection; //Field offset: 0x48
		public bool iso; //Field offset: 0x54
		public Vector3 cameraup; //Field offset: 0x58
		public BrushShape brushshape; //Field offset: 0x64
		public Vector3[] position; //Field offset: 0x68
		public Vector2[] points; //Field offset: 0x70
		public Single[] brushsize; //Field offset: 0x78
		public Color[] colors; //Field offset: 0x80
		public float rotation; //Field offset: 0x88
		public Vector3 normal; //Field offset: 0x8C
		public Vector3 decalsize; //Field offset: 0x98
		public Texture texture; //Field offset: 0xA8
		public Rect rect; //Field offset: 0xB0
		public float size; //Field offset: 0xC0
		public float hardness; //Field offset: 0xC4
		public bool frontonly; //Field offset: 0xC8
		public bool erasemode; //Field offset: 0xC9
		public bool meshmode; //Field offset: 0xCA
		public Byte[] bitmap_image; //Field offset: 0xD0
		public int current_order; //Field offset: 0xD8
		public int group; //Field offset: 0xDC
		public int nextitem; //Field offset: 0xE0
		public int oldgroup; //Field offset: 0xE4
		public int index; //Field offset: 0xE8
		public Matrix4x4 tm; //Field offset: 0xEC
		public Byte[] polygonlist; //Field offset: 0x130

		public History() { }

	}

	public static RenderTexture test1; //Field offset: 0x0
	private const int LayerThumbnailSize = 64; //Field offset: 0x0
	public static RenderTexture test2; //Field offset: 0x8
	public static RenderTexture test3; //Field offset: 0x10
	private static String[] previewTex; //Field offset: 0x18
	private static RenderTextureFormat[] R8RenderFormats; //Field offset: 0x20
	private static RenderTextureFormat r8RenderFormat; //Field offset: 0x28
	private static int _maxstack; //Field offset: 0x2C
	private static int _minstack; //Field offset: 0x30
	private static Texture _whitetexture; //Field offset: 0x38
	private Dictionary<RenderTexture, RenderTexture> thumbnailTextures; //Field offset: 0x18
	private Dictionary<RenderTexture, RenderTexture> previewTextures; //Field offset: 0x20
	private Dictionary<String, RenderTexture> previewCacheTextures; //Field offset: 0x28
	private Dictionary<String, Int32> lastBakedPreviewHistoryIndex; //Field offset: 0x30
	private Dictionary<String, Boolean> previewCacheIsFullState; //Field offset: 0x38
	private Dictionary<String, RenderTexture> renderTextures; //Field offset: 0x40
	[CompilerGenerated]
	private bool <CurrentPreviewStrokeIsEraser>k__BackingField; //Field offset: 0x48
	private bool _parametricPreviewActive; //Field offset: 0x49
	private int _parametricPreviewLayerId; //Field offset: 0x4C
	private string _parametricPreviewChannel; //Field offset: 0x50
	private RenderTexture _cachedBelowLayers; //Field offset: 0x58
	private RenderTexture _cachedAboveLayers; //Field offset: 0x60
	private RenderTexture _cachedParametricContent; //Field offset: 0x68
	private RenderTexture _parametricPreviewResult; //Field offset: 0x70
	private RenderTexture _parametricPreviewSingleLayer; //Field offset: 0x78
	private float _parametricPreviewOpacity; //Field offset: 0x80
	private BlendType _parametricPreviewBlendType; //Field offset: 0x84
	private bool _hasAboveLayers; //Field offset: 0x88
	private Color[] colorBuffer; //Field offset: 0x90
	private Vector3[] positionBuffer; //Field offset: 0x98
	private Single[] sizeBuffer; //Field offset: 0xA0
	public int materialIndex; //Field offset: 0xA8
	private Material cloneMaterial; //Field offset: 0xB0
	private Material previewMaterial; //Field offset: 0xB8
	private Material texturePreviewMaterial; //Field offset: 0xC0
	public bool isShowingMaterial; //Field offset: 0xC8
	private bool enablePainting; //Field offset: 0xC9
	private bool activate; //Field offset: 0xCA
	public Material m_Material; //Field offset: 0xD0
	[SerializeReference]
	private List<HistoryCommand> historyData; //Field offset: 0xD8
	[SerializeField]
	private int historyPosition; //Field offset: 0xE0
	[SerializeField]
	private SelectionSnapshot currentSelection; //Field offset: 0xE8
	private TexturePaintLayer currentLayerSubscribedForMaskChange; //Field offset: 0xF0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"layerId", "channel"})]
	private HashSet<ValueTuple`2<Int32, String>> bitmapLayerDirtyForSerializedPng; //Field offset: 0xF8
	private bool painting3DSoloLayerComposite; //Field offset: 0x100
	private readonly PropertiesObject obj; //Field offset: 0x108
	[CompilerGenerated]
	private string <CurrentEditor>k__BackingField; //Field offset: 0x110
	[SerializeField]
	private int resolution; //Field offset: 0x118
	[SerializeField]
	private int _textureWidth; //Field offset: 0x11C
	[SerializeField]
	private int _textureHeight; //Field offset: 0x120
	[SerializeField]
	private bool heightAsNormal; //Field offset: 0x124
	[SerializeField]
	private float heightAsNormalStrength; //Field offset: 0x128
	[SerializeField]
	private ColorSpace colorSpace; //Field offset: 0x12C
	private int previewResolution; //Field offset: 0x130
	[SerializeField]
	private int selectedChannel; //Field offset: 0x134
	public List<TexturePaintChannel> m_Channel; //Field offset: 0x138
	public List<TextureBakeData> m_BakeTexture; //Field offset: 0x140
	private UModelerXEditableMesh modeler; //Field offset: 0x148
	public List<TexturePaintOutput> m_Output; //Field offset: 0x150
	private bool historyNeedsExecuteAll; //Field offset: 0x158
	private List<HistoryCommand> historyBak; //Field offset: 0x160
	private int historyPosBak; //Field offset: 0x168
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x170
	[CompilerGenerated]
	private EventHandler Updated; //Field offset: 0x178
	private bool pendingSelectionRestoreAfterDeserialize; //Field offset: 0x180
	private List<HistoryCommand> historyForPreview; //Field offset: 0x188
	private CommandMoveSelection moveSelectionPreviewCommand; //Field offset: 0x190
	private CommandFreeTransform freeTransformPreviewCommand; //Field offset: 0x198
	[SerializeField]
	private List<History> history; //Field offset: 0x1A0
	[SerializeField]
	private int historyPos; //Field offset: 0x1A8
	private Dictionary<Command, Type> convertOldCommandType; //Field offset: 0x1B0
	private int selectedLayer; //Field offset: 0x1B8
	public Int32[] selectedLayers; //Field offset: 0x1C0
	public List<TexturePaintLayer> m_Layer; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly TexturePaintLayer <RootLayer>k__BackingField; //Field offset: 0x1D0
	public Int32[] m_LayerOrder; //Field offset: 0x1D8
	private int _suppressLayerPropertyChangedCount; //Field offset: 0x1E0
	private readonly HashSet<String> pendingUpdatedChannels; //Field offset: 0x1E8
	private readonly HashSet<Int32> pendingThumbnailLayerIds; //Field offset: 0x1F0
	private bool requiresFullLayerRefresh; //Field offset: 0x1F8

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler Updated
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public IList<TexturePaintChannel> Channels
	{
		 get { } //Length: 8
	}

	public ColorSpace ColorSpace
	{
		 get { } //Length: 7
		 set { } //Length: 120
	}

	public override string CurrentEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal bool CurrentPreviewStrokeIsEraser
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool EnablePainting
	{
		 get { } //Length: 8
		 set { } //Length: 119
	}

	public override string GUID
	{
		 get { } //Length: 40
	}

	internal bool HasPendingHistoryReplay
	{
		internal get { } //Length: 8
	}

	public bool HeightAsNormal
	{
		 get { } //Length: 8
		 set { } //Length: 119
	}

	public float HeightAsNormalStrength
	{
		 get { } //Length: 9
		 set { } //Length: 119
	}

	public private int HistoryPos
	{
		 get { } //Length: 7
		private set { } //Length: 86
	}

	public bool IsActivate
	{
		 get { } //Length: 8
	}

	public override bool IsEnabled
	{
		 get { } //Length: 3
	}

	public bool IsParametricTransformPreviewActive
	{
		 get { } //Length: 5
	}

	public bool IsTransparentMaterial
	{
		 get { } //Length: 154
	}

	public IList<TexturePaintLayer> Layers
	{
		 get { } //Length: 8
	}

	private Mesh m_Mesh
	{
		private get { } //Length: 110
	}

	public Material Material
	{
		 get { } //Length: 7
	}

	public internal UModelerXEditableMesh Modeler
	{
		 get { } //Length: 8
		internal set { } //Length: 43
	}

	public bool Painting3DSoloLayerComposite
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public int PreviewResolution
	{
		 get { } //Length: 7
		 set { } //Length: 111
	}

	public static RenderTextureFormat R8RenderFormat
	{
		 get { } //Length: 187
	}

	public int Resolution
	{
		 get { } //Length: 7
		 set { } //Length: 117
	}

	public TexturePaintLayer RootLayer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TexturePaintChannel SelectedChannel
	{
		 get { } //Length: 160
		 set { } //Length: 526
	}

	public int SelectedChannelIndex
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public int SelectedLayer
	{
		 get { } //Length: 7
		 set { } //Length: 86
	}

	public int SelectedLayerIndex
	{
		 get { } //Length: 112
	}

	public Int32[] SelectedLayers
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public SelectionSnapshot SelectionCache
	{
		 get { } //Length: 8
	}

	public String[] ShaderVariables
	{
		 get { } //Length: 368
	}

	public bool ShowMaterial
	{
		 get { } //Length: 8
		 set { } //Length: 119
	}

	public private int TextureHeight
	{
		 get { } //Length: 23
		private set { } //Length: 7
	}

	public private int TextureWidth
	{
		 get { } //Length: 23
		private set { } //Length: 2397
	}

	public bool VersionCollided
	{
		 get { } //Length: 23
	}

	private static Texture WhiteTexture
	{
		private get { } //Length: 498
	}

	private static TexturePaintData() { }

	private TexturePaintData() { }

	[CompilerGenerated]
	private bool <BakeAllHistoryToPreviewCache>b__49_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <BakeAllHistoryToPreviewCacheForErase>b__50_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <BeginParametricTransformPreview>b__66_0(int id) { }

	[CompilerGenerated]
	private bool <DrawBrushArray2DToSelectedLayerTexture>b__356_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawBrushArray2DToSelectedLayerTexture>b__358_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawBrushArray3DToSelectedLayerTexture>b__359_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawBrushToSelectedLayerTexture>b__353_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawFloodFill>b__287_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawFloodFill>b__289_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawGradientToTexture>b__362_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawPolygon>b__286_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	private bool <DrawPolygon>b__288_0(TexturePaintProperty item) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	public void add_Updated(EventHandler value) { }

	private void AddCommand(HistoryCommand command, bool executeCommand = true) { }

	public void AddEraseSelectionContent(int layerId, string channel, int resolution, Byte[] beforeTextureBytes, Byte[] afterTextureBytes) { }

	private void AddHistoryItem(HistoryCommand historyItem) { }

	public void AddLayer(Type layerType, int layerId, string name, Color color, int group, int index) { }

	public void AddLayer(TexturePaintLayer layer, TexturePaintProperty[] properties = null) { }

	public void AddMoveSelectionPreview(int layerId, string channel, SelectionSnapshot beforeState) { }

	public TexturePaintChannel AddNewChannel(string name, string shaderval) { }

	internal TexturePaintLayer AddNewLayer(int layerId, Type layerType, string layerName, BlendType blendType, Color color, int group, int insertIndex) { }

	public void AddSnapshot(int layerId, string channel, Byte[] bitmapImage) { }

	public void AddSnapshot(int layerId, string channel, Byte[] bitmapImage, bool isRawFormat) { }

	internal void AddSnapshot(int layerid, string channel) { }

	private void AddSnapshotFromRenderTexture(int layerId, string channel, RenderTexture rt, bool isLinear) { }

	public void ApplyCurrentSelectionCache(int layerId, string channel) { }

	private void ApplyDeltaMatrixToPolygon(SelectionSnapshot selection, Matrix4x4 deltaUV) { }

	public void ApplyFreeTransformSelection(Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV) { }

	public void ApplyFreeTransformSelection(Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null) { }

	public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV, Vector2[] newQuadCorners, SelectionSnapshot beforeState) { }

	public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, SelectionSnapshot beforeState) { }

	public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, SelectionSnapshot beforeState) { }

	public void ApplyFreeTransformToSnapshot(SelectionSnapshot snapshot, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV) { }

	public void ApplyFreeTransformToSnapshot(SelectionSnapshot snapshot, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null) { }

	public void ApplyLayerSelection(TexturePaintLayer layer, Int32[] layerIds) { }

	private void ApplyMaterial(Material material, bool shouldApplyRenderTarget) { }

	public void ApplyMaterial() { }

	public void ApplyMoveSelection(Vector2 offsetUV) { }

	private void ApplyShaderKeywords(Material material, string shaderVariable) { }

	public void BakeAllHistoryToPreviewCache() { }

	public void BakeAllHistoryToPreviewCacheForErase() { }

	public void BakeHistoryToPreviewCache(string channel, int layerId) { }

	public void BakeHistoryToPreviewCacheForErase(string channel, int layerId) { }

	public void BeginBatchLayerUpdate() { }

	public void BeginParametricTransformPreview(int layerId, string channel) { }

	public bool CaptureBaseAndSelectionContent(int layerId, string channel, SelectionSnapshot selection) { }

	public void ChangeLayerGroupAndOrder(int layerId, int group, int nextItem) { }

	public void ChangeResolution(int newResolution) { }

	public void ChangeResolution(int width, int height) { }

	internal void ChangeResolutionInternal(int resolution) { }

	internal void ChangeResolutionInternal(int width, int height, int layerid, string channel) { }

	internal void ChangeResolutionInternal(int width, int height) { }

	internal void ChangeResolutionInternal(int resolution, int layerid, string channel) { }

	private RenderTexture ChangeTextureSize(RenderTexture src, int width, int height, bool linear = false) { }

	private RenderTexture ChangeTextureSize(RenderTexture src, int size, bool linear = false) { }

	internal void CheckMaterial() { }

	public void CheckSnapshot(int layerid) { }

	private void Clear(int layer, string channel, Color c) { }

	public void ClearAllPreviewCache() { }

	internal void ClearBitmapLayerDirtySet() { }

	public void ClearFreeTransformPreview() { }

	public void ClearLayer(int layerId, string channel, Color color) { }

	internal void ClearLayerInternal(int layerid, string channel, Color color) { }

	public void ClearLayerSelection() { }

	public void ClearMoveSelectionPreview() { }

	public void ClearPreviewBrush() { }

	public void ClearPreviewCache(string channel) { }

	public void ClearSelection(int layerId, string channel) { }

	public void ClearSelectionTextureCache() { }

	private Material CloneMaterialFromModel() { }

	private void CollectLayersByOrder(List<TexturePaintLayer> order, int group, bool recur) { }

	private void CollectLayersByOrder(List<Int32> order, int group, bool recur) { }

	private bool CombineBrush2DCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3[] brushPositions, Single[] brushSizes, Color[] brushColors, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly) { }

	private bool CombineBrushArrayCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3[] brushPositions, Single[] brushSizes, Color[] brushColors, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly) { }

	private bool CombineBrushCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3 brushPosition, float brushSize, Color brushColor, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly) { }

	private bool CombineGradientCommand(int layerId, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient) { }

	private void CommitDrawBrushPreviewForChannel(int layerId, string channel, RenderTexture rt, int lastIndex, bool isLinear) { }

	private void CommitEraserPreviewForChannel(int layerId, string channel, RenderTexture rt, int lastIndex) { }

	private void CommitPreviewToSnapshot() { }

	private bool CompareMaterials(Material a, Material b) { }

	private HistoryCommand ConvertOldCommand(History oldHistory) { }

	private void ConvertOldCommands() { }

	public int CountChannel(string channel) { }

	private int CountDrawCommand(int layerId, string channel) { }

	internal TexturePaintBitmap CreateBitmap(string channel) { }

	private static Material CreateCloneMaterial(Material originalMaterial) { }

	public void CreateMask(int layerId, Color color, Byte[] images, bool stackHistory) { }

	private Material CreateMaterialWithHideFlags(Shader shader) { }

	private Material CreateMaterialWithHideFlags(Material sourceMaterial) { }

	public void CreatePolygonMask() { }

	private void CreatePreviewMaterials(Material preview, Material preview2) { }

	private RenderTexture CreateSelectionMaskByMovingOffset(RenderTexture sourceMask, int width, int height, Vector2 offsetUV) { }

	private RenderTexture CreateSelectionMaskFromPolygon(int width, int height, List<Vector2> polygonPoints, Vector2 offsetUV) { }

	public RenderTexture CreateSelectionMaskTexture(SelectionSnapshot selection) { }

	public RenderTexture CreateSelectionMaskTexture(Vector2 offsetUV) { }

	public static string DefaultShaderValue(string channel) { }

	private static void DestroyAndClearTextures(Dictionary<T, RenderTexture> textures) { }

	private void DrawBrush(int layerId, string channel, Vector3 brushPosition, float brushSize, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, Color color, bool isPreviewBrush, bool isCombineable = false) { }

	private void DrawBrush2D(int layerId, string channel, Vector3[] brushPositions, Single[] brushSizes, Color[] brushColors, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombineable, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	private void DrawBrushArray(int layerId, string channel, Vector3[] brushPositions, Single[] brushSizes, Single[] opacities, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, Color color, bool isPreviewBrush, bool isCombineable = false, bool lineMode = false) { }

	public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, Single[] brushSizes, Single[] opacities, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float brushSize, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset) { }

	public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, Single[] brushSizes, Single[] opacities, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float brushSize, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, Color brushColor) { }

	public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, Single[] brushSizes, Single[] opacities, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor) { }

	public void DrawBrushArray3DToSelectedLayerTexture(Vector3[] brushPositions, Vector3[] normals, float rotation, Vector3[] sizes, Single[] brushSizes, Single[] opacities, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, bool lineMode) { }

	public static void DrawBrushArrayToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, IList<Vector3> brushPositions, IList<Single> brushSizes, IList<Color> brushColors, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1, float textureHeight = 1, bool lineMode = false) { }

	public void DrawBrushToSelectedLayerTexture(Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, float brushSize, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, bool isTextureSpace, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public static void DrawBrushToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, Vector3 brushPosition, float brushSize, Color brushColor, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1, float textureHeight = 1) { }

	internal void DrawEllipse2D(int layerId, string channel, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreviewBrush, SelectionSnapshot selectionBefore = null) { }

	public void DrawEllipseToTexture(int layerId, string channel, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreview, SelectionSnapshot selectionBefore = null) { }

	public void DrawFloodFill(Byte[] floodMask, int resolution, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor) { }

	public void DrawFloodFill(Byte[] floodMask, int resolution, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	private void DrawFloodFill(int layerId, string channel, Byte[] floodMask, int resolution, Color color, bool eraseMode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	private void DrawGradient2D(int layerId, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient, bool isPreviewBrush, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public void DrawGradientToTexture(Vector2 startUV, Vector2 endUV, Gradient gradient, bool isPreview, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	private void DrawLayerIntoTiff(TexturePaintLayer layer, string channelName, TiffWriter tiffWriter) { }

	private RenderTexture DrawLayerStickerToTexture(bool isThumbnail, TexturePaintLayer layer, TexturePaintProperty property, string channel, float alpha, RenderTexture sourceTexture, RenderTexture targetTexture) { }

	internal void DrawLine2D(int layerId, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, bool isPreviewBrush, SelectionSnapshot selectionBefore = null) { }

	public void DrawLineToTexture(int layerId, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, bool isPreview, SelectionSnapshot selectionBefore = null) { }

	private void DrawPolygon(int layerId, string channel, Byte[] polygonList, Color color, bool eraseMode, bool meshMode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public void DrawPolygon(Byte[] polygonlist, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null) { }

	public void DrawPolygon(Byte[] polygonlist, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor) { }

	internal void DrawRectangle2D(int layerId, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreviewBrush, SelectionSnapshot selectionBefore = null) { }

	public void DrawRectangleToTexture(int layerId, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreview, SelectionSnapshot selectionBefore = null) { }

	private void DrawSticker(int layerId, string channel, Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Texture texture, Color color, bool isPreviewBrush, bool isCombineable) { }

	private void DrawSticker2D(int layerId, string channel, Vector3 brushPosition, float rotation, float size, Texture texture, Color color, bool isPreviewBrush, bool isCombineable) { }

	public static void DrawStickerArrayToTexture(RenderTexture targetTexture, BrushSettings brushSettings, IList<Vector3> decalPosition, IList<Vector3> decalNormal, IList<Single> decalRotation, IList<Vector3> decalSize, IList<Color> decalColor, Texture sourceTexture, Texture maskTexture, Mesh meshToUse, int materialIndexToUse) { }

	public static void DrawStickerToTexture(RenderTexture targetTexture, BrushSettings brushSettings, Vector3 decalPosition, Vector3 decalNormal, float decalRotation, Vector3 decalSize, Color decalColor, Texture sourceTexture, Texture maskTexture, Mesh meshToUse, int materialIndexToUse) { }

	internal void DrawText2D(int layerId, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor, bool isPreviewBrush) { }

	public void DrawTextToTexture(int layerId, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor, bool isPreview) { }

	public void DrawTexture(int layerId, string channel, Byte[] bitmapImage) { }

	public void DrawTextureInternal(int layerid, string channel, Texture texture) { }

	private static void DrawThumbnailBorder(RenderTexture target) { }

	public void DuplicateLayer(int layerId, int newLayerId, int groupId) { }

	public Byte[] EncodeBitmapForExport(string shaderval) { }

	public Byte[] EncodeChannel(string channelName) { }

	public static Byte[] EncodePng(RenderTexture texture, bool alphaChannel = false, bool isLinear = false) { }

	public static Byte[] EncodePngExport(RenderTexture texture, bool convertLinearToSrgbForPng = true) { }

	public static Byte[] EncodeRaw(RenderTexture texture, bool alphaChannel = false, bool isLinear = false) { }

	public TiffWriter EncodeTiffWithLayer(string channelName) { }

	public void EndBatchLayerUpdate() { }

	public void EndParametricTransformPreview() { }

	public bool EnsureSelectionSnapshotRTsFromBytes(SelectionSnapshot snapshot, RenderTexture formatReference = null) { }

	internal static void EraseBrushToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, Vector3[] brushPosition, Single[] brushSize, Color[] eraseColor, Mesh meshToUse, int materialIndexToUse, float textureSpaceX = 1, float textureSpaceY = 1) { }

	private void ExecHistory(int layerId, int end, int current, bool forceExecute) { }

	private void ExecHistory(int layerId, string channel, int begin, int end) { }

	private void ExecuteAction(HistoryCommand action) { }

	private Byte[] ExtractChannelAsBitmap(RenderTexture source, ChannelMask mask, bool isLinear) { }

	internal static T[] FillArray(T value, int length) { }

	public bool FillSnapshotWithBaseAndContent(SelectionSnapshot snapshot) { }

	private RenderTexture FillToTexture(TexturePaintProperty property, string channel, TexturePaintLayer layer, bool isThumbnail, RenderTexture sourceTexture, float alpha, RenderTexture targetTexture) { }

	public TexturePaintChannel FindChannel(string channel) { }

	private HistoryCommand FindCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIsometric, bool isFrontOnly) { }

	private HistoryCommand FindSameGradientCommand(int layerId, string channel, Gradient gradient) { }

	private void FlushPendingLayerRefresh() { }

	private Byte[] GeneratChannelImageWithoutBackgroundColor(string channel) { }

	public int GenerateNewLayerID() { }

	public IList<TexturePaintChannel> get_Channels() { }

	public ColorSpace get_ColorSpace() { }

	[CompilerGenerated]
	public override string get_CurrentEditor() { }

	[CompilerGenerated]
	internal bool get_CurrentPreviewStrokeIsEraser() { }

	public bool get_EnablePainting() { }

	public override string get_GUID() { }

	internal bool get_HasPendingHistoryReplay() { }

	public bool get_HeightAsNormal() { }

	public float get_HeightAsNormalStrength() { }

	public int get_HistoryPos() { }

	public bool get_IsActivate() { }

	public override bool get_IsEnabled() { }

	public bool get_IsParametricTransformPreviewActive() { }

	public bool get_IsTransparentMaterial() { }

	public IList<TexturePaintLayer> get_Layers() { }

	private Mesh get_m_Mesh() { }

	public Material get_Material() { }

	public UModelerXEditableMesh get_Modeler() { }

	public bool get_Painting3DSoloLayerComposite() { }

	public int get_PreviewResolution() { }

	public static RenderTextureFormat get_R8RenderFormat() { }

	public int get_Resolution() { }

	[CompilerGenerated]
	public TexturePaintLayer get_RootLayer() { }

	public TexturePaintChannel get_SelectedChannel() { }

	public int get_SelectedChannelIndex() { }

	public int get_SelectedLayer() { }

	public int get_SelectedLayerIndex() { }

	public Int32[] get_SelectedLayers() { }

	public SelectionSnapshot get_SelectionCache() { }

	public String[] get_ShaderVariables() { }

	public bool get_ShowMaterial() { }

	public int get_TextureHeight() { }

	public int get_TextureWidth() { }

	public bool get_VersionCollided() { }

	private static Texture get_WhiteTexture() { }

	public static TexturePaintBitmap GetBitmap(TexturePaintLayer layer, string channel) { }

	internal TexturePaintBitmap GetBitmap(int layerId, string channel, bool create, bool stackHistory = true) { }

	public Byte[] GetBitmapFromBaseMaterial(string shaderval, ChannelMask mask) { }

	public Byte[] GetBitmapFromBaseMaterial(string shaderval) { }

	private static float GetBrushGrayscaleValue() { }

	public RenderTexture GetChannelTexture(string channel, bool preview = false) { }

	public RenderTexture GetChannelTextureWithoutBackground(string channel) { }

	public EdMesh GetEdMesh() { }

	public override GameObject GetGameObject() { }

	internal IReadOnlyList<HistoryCommand> GetHistoryData() { }

	public HistoryCommand GetLastHistoryCommand() { }

	public TexturePaintLayer GetLayer(int layerId) { }

	public RenderTexture GetLayerMaskThumbnail(int layerid, int size) { }

	[IteratorStateMachine(typeof(<GetLayers>d__338))]
	private IEnumerable<TexturePaintLayer> GetLayers(TexturePaintLayer layer) { }

	public RenderTexture GetLayerThumbnail(int layerid, string channel, int size) { }

	private Material GetMaterialForType(MaterialType materialType) { }

	internal Mesh GetMesh() { }

	private List<Int32> GetOrderedLayerIds(int groupId) { }

	public Texture GetOutputTexture(string shaderval) { }

	public RenderTexture GetParametricPreviewResult() { }

	public RenderTexture GetParametricPreviewSingleLayer() { }

	public RenderTexture GetPreviewCacheTexture(string channel, RenderTextureFormat texFormat, int size, bool linear = false) { }

	public RenderTexture GetPreviewCacheTexture(string channel, RenderTextureFormat texFormat, int width, int height, bool linear = false) { }

	public RenderTexture GetRenderTexture(int layerid, string channel) { }

	public RenderTexture GetRenderTexture(string id, RenderTextureFormat texFormat, int width, int height, bool linear = false) { }

	public RenderTexture GetRenderTexture(string id, RenderTextureFormat texFormat, int size, bool linear = false) { }

	public RenderTexture GetResolveTexture(string shaderval, bool previewUpdate) { }

	public TexturePaintLayer GetSelectedLayer() { }

	private static String[] GetShaderValueCandidates(string channel) { }

	internal static RenderTexture GetTemporaryRenderTexture(int width, int height, int depth, RenderTextureFormat textureFormat, bool linear = false) { }

	internal static RenderTexture GetTemporaryRenderTexture(int width, int height, RenderTextureFormat textureFormat, bool linear = false) { }

	public PixelFormat GetTextureFormat(string channel) { }

	private static float GetThumbnailBorderThickness(RenderTexture target) { }

	private static string GetThumbnailIconName(TexturePaintLayer layer) { }

	public override Transform GetTransform() { }

	internal bool HasAnyBitmapLayerDirty() { }

	public bool HasChannel(int layerid, string channel) { }

	internal bool HasRenderTexture(int layerid, string channel) { }

	public bool Init(SourceMesh sourceMesh, Material preview, Material preview2, ColorSpace colorSpace) { }

	internal void InitData(int resolution, int selectedChannel) { }

	public void InitializeWithoutModeler() { }

	public TexturePaintChannel InsertNewChannel(int index, string name, string shaderval) { }

	public void InsertNewChannel(int index, TexturePaintChannel channel, TexturePaintProperty[] properties) { }

	public void InvertSelection(int layerId, string channel, SelectionSnapshot invertedState) { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	public override bool IsCheckActivate() { }

	internal static bool IsMaterialInitialized() { }

	private void Layer_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	private void LoadBitmap() { }

	private static Texture LoadThumbnailIconTexture(TexturePaintLayer layer) { }

	internal void MarkAllBitmapLayersDirty() { }

	internal void MarkBitmapLayerDirty(int layerId, string channel) { }

	public void MergeGroupToLayer(int targetLayerId, int sourceLayerId) { }

	public void MoveSelection2D(int layerId, string channel, SelectionSnapshot beforeState, Vector2 offsetUV) { }

	public void MoveSelection2D(int layerId, string channel, SelectionSnapshot beforeState, Vector2 offsetUV, Vector2[] newQuadCorners) { }

	private static void NormalizeSelectionTransform(SelectionSnapshot snapshot) { }

	internal void NotifyBitmapSerializedDataDirtyAfterHistoryCommand(HistoryCommand action) { }

	public static void OldDrawBrushArrayToTexture(RenderTexture targetTexture, BrushSettings brushSettings, IList<Vector3> brushPositions, IList<Single> brushSizes, IList<Color> brushColors, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1, float textureHeight = 1, bool lineMode = false) { }

	internal static void OldEraseBrushToTexture(RenderTexture targetTexture, BrushSettings brushSettings, Vector3[] brushPositions, Single[] brushSizes, Color[] eraseColors, Mesh meshToUse, int materialIndexToUse) { }

	private void OnCurrentLayerPropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public override void OnEnterEditor() { }

	public override void OnExitEditor() { }

	public override void OnInitialize() { }

	public void OnPostSave() { }

	public void OnPreSave() { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	protected override void OnUpdated(EventArgs e) { }

	public void PasteSelectionContent(int layerId, string channel, Vector2 offsetUV, Byte[] baseTextureBytes, Byte[] selectionContentBytes, int textureResolution, int selectionMaskResolution, Byte[] selectionMaskPixels) { }

	public bool ProcessAddOrSubtractSelection(SelectionSnapshot newDrawnSelection, bool add, out SelectionSnapshot result, out bool selectionHadOffset) { }

	public SelectionSnapshot ProcessInvertSelection() { }

	private bool ProcessPreviewBrush(string channel, RenderTexture mainTex, int layerid) { }

	public void ProcessSelection2D(SelectionCommand command) { }

	private void QueueLayerRefresh(TexturePaintLayer layer, string propertyName) { }

	public void RasterizeLayerToLayer(int targetLayerId, int sourceLayerId) { }

	public bool RecaptureContentRTOnly(int layerId, string channel) { }

	private void RefreshChangedLayer(TexturePaintLayer layer, string propertyName) { }

	internal void RefreshChannelTexture(string channel) { }

	private void RefreshLayerAndChannelAfterRestore(int layerId, string channel) { }

	private void RefreshSelectionMask(SelectionSnapshot selection) { }

	internal static void ReleaseTemporaryRenderTexture(RenderTexture renderTextureContainer) { }

	public void ReleaseTexture() { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	public void remove_Updated(EventHandler value) { }

	public bool RemoveChannel(string channel, bool stackHistory) { }

	public void RemoveLayer(int layerId, bool stackHistory) { }

	public void RemoveLayer(int layerId, int currentGroup, int currentOrder) { }

	public void RemoveMask(int layerId, bool stackHistory) { }

	private RenderTexture RenderGroupLayer(TexturePaintLayer layer, RenderTexture sourceTexture, string channel, RenderTexture destinationTexture, bool isPreviewBrush, bool isThumbnail, float alpha) { }

	private RenderTexture RenderLayer(TexturePaintLayer layer, string channel, bool thumnnail, RenderTexture src, float alpha, RenderTexture dest) { }

	public RenderTexture RenderLayer(int layerId, string channel) { }

	private void RenderLayer(RenderTexture rt, string channel, bool previewbrush) { }

	public void RenderLayerMask(TexturePaintLayer layer, RenderTexture dest) { }

	private void RenderLayersInOrder(RenderTexture rt, string channel, bool previewbrush, List<Int32> order) { }

	private RenderTexture RenderLayerTexture(TexturePaintLayer layer, string channel, RenderTexture sourceTexture, RenderTexture destinationTexture, bool isThumbnail, bool isPreviewBrush = false) { }

	private void RenderLayerThumbnailIcon(TexturePaintLayer layer, RenderTexture target, bool drawWhiteBorder) { }

	private void RenderLayerThumbnailPreview(TexturePaintLayer layer, string channel, RenderTexture target, bool isLinear, bool useCheckboardBackground, bool drawWhiteBorder) { }

	private RenderTexture RenderParametricLayer(TexturePaintLayer layer, string channel, RenderTexture sourceTexture, RenderTexture destinationTexture, bool isThumbnail, float layerOpacity) { }

	public bool RenderSelectionSnapshotToTarget(RenderTexture target, SelectionSnapshot snapshot) { }

	internal void ResetMaterial() { }

	private void ResetPreviewMaterial(Material preview, Material preview2) { }

	public static string ResolveShaderValue(string channel, Material material) { }

	private void RestoreHistory(int from, int to) { }

	private void RestoreHistoryAll(int end) { }

	internal void RestoreSnapshot(int layerid, string channel, Byte[] bitmap_image, bool isRawFormat, int width, int height) { }

	internal void RestoreSnapshot(int layerid, string channel, Byte[] bitmap_image, bool isRawFormat, int resolution) { }

	internal void RestoreSnapshot(int layerid, string channel, Byte[] bitmap_image) { }

	private static Vector2 RotatePoint(Vector2 p, Vector2 center, float rad) { }

	public void SelectAll(int layerId, string channel) { }

	public void SelectChannel(int index) { }

	public void Selection(SelectionSnapshot afterState) { }

	public void SelectLayer(TexturePaintLayer layer) { }

	public void SelectLayerByIndex(int index) { }

	public void set_ColorSpace(ColorSpace value) { }

	[CompilerGenerated]
	public override void set_CurrentEditor(string value) { }

	[CompilerGenerated]
	internal void set_CurrentPreviewStrokeIsEraser(bool value) { }

	public void set_EnablePainting(bool value) { }

	public void set_HeightAsNormal(bool value) { }

	public void set_HeightAsNormalStrength(float value) { }

	private void set_HistoryPos(int value) { }

	internal void set_Modeler(UModelerXEditableMesh value) { }

	public void set_Painting3DSoloLayerComposite(bool value) { }

	public void set_PreviewResolution(int value) { }

	public void set_Resolution(int value) { }

	public void set_SelectedChannel(TexturePaintChannel value) { }

	public void set_SelectedChannelIndex(int value) { }

	public void set_SelectedLayer(int value) { }

	public void set_SelectedLayers(Int32[] value) { }

	public void set_ShowMaterial(bool value) { }

	private void set_TextureHeight(int value) { }

	private void set_TextureWidth(int value) { }

	public void SetCurrentSelectionState(SelectionSnapshot state) { }

	public void SetFreeTransformSelectionPreview(int layerId, string channel, RenderTexture baseRT, RenderTexture selectionContentRT, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, int textureResolution, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null) { }

	public void SetFreeTransformSelectionPreview(int layerId, string channel, RenderTexture baseRT, RenderTexture selectionContentRT, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, int textureResolution) { }

	public void SetOutputTexture(string shaderval, Texture texture) { }

	public void SetPreviewTexture(Texture textureToPreview) { }

	private void SetRenderTexture(int layerid, string channel, RenderTexture tex) { }

	private void SetRenderTexture(string id, RenderTexture tex) { }

	public void SetResolution(int inResolution) { }

	private void SetupPainting() { }

	private bool ShouldEncodePngWithSrgbGamma(string channelName) { }

	private static bool ShouldSkipLayerRefresh(string propertyName) { }

	private void SortLayersByHierarchyOrder(IList<TexturePaintLayer> hierarchyOrder) { }

	public void StoreSelectionContentManual(int layerId, string channel, int resolution, Byte[] baseBytes, Byte[] selectionContentBytes, SelectionSnapshot selection) { }

	internal void SubscribeToCurrentLayerForMaskChange() { }

	public void SyncCommandsAfterHistoryReplay() { }

	private override object System.IServiceProvider.GetService(Type serviceType) { }

	public void TestBrush() { }

	public void TestBrush(int layer, bool mask) { }

	public void TextureDilation(int layerId, int dilationPixel) { }

	public void TransferPreviewBrushToHistory() { }

	internal void TriggerPendingHistoryReplay() { }

	private override int Tripolygon.UModelerX.Runtime.IEditorObject.GetInstanceID() { }

	public bool TryGetCachedCaptureBytes(int layerId, string channel, out Byte[] baseBytes, out Byte[] selectionContentBytes, out int textureResolution, out Vector2 selectionOriginTexturePos, out bool isRawFormat) { }

	public bool TryGetCachedCaptureRT(int layerId, string channel, out int textureResolution, out RenderTexture baseRT, out RenderTexture contentRT, out RenderTexture maskRT) { }

	private static bool TryResolveSingleChannelRefresh(TexturePaintLayer layer, string propertyName, out string channel) { }

	private void TryRestoreCollidedVersion() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void UpdateAllShaderVariables() { }

	public void UpdateAllTexture() { }

	public void UpdateAllTextureWithPreviewBrush() { }

	public void UpdateAllThumbnail() { }

	public void UpdateBitmapLayer(bool flushAllLayers = false) { }

	internal void UpdateCurrentTexture() { }

	public void UpdateHistory(int position, bool forceExecute = false) { }

	public void UpdateLinkSync(UModelerXEditableMesh modeler) { }

	public void UpdateMaterial(Material[] materials, MaterialType materialType) { }

	private void UpdateMaterialProperties(MaterialType materialType) { }

	public void UpdateMoveSelectionPreview(Vector2 offsetUV) { }

	public void UpdateParametricTransformPreview(Matrix4x4 contentToWorld) { }

	private void UpdatePreviewMaterialTextures() { }

	public void UpdateSelectionCacheResolution(int oldResolution, int newResolution) { }

	public bool UpdateSelectionContentFromLayer(int layerId, string channel, SelectionSnapshot selection) { }

	internal void UpdateTexture(string channel) { }

	private void UpdateTexture(RenderTexture rt, string channel, bool previewbrush = false) { }

	public RenderTexture UpdateTextureForPreviewResolution(RenderTexture tex, bool singleChannel, bool create = false) { }

	internal void UpdateThumbnail(RenderTexture tex, bool singleChannel) { }

	public void UpdateThumbnail(int layerid, string channel) { }

}

