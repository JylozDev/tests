namespace Tripolygon.UModelerX.Runtime;

[UMPropertyGroup]
[UMStaticProperty(typeof(PaintBrushSettings), new IL2CPP_TYPE_STRING[] {"ProjectionType"})]
public class TexturePaintLayer : INotifyPropertyChanged, ISerializationCallbackReceiver
{
	internal enum ParametricShapeKind : int
	{
		Rectangle = 0,
		Ellipse = 1,
		Line = 2,
	}

	internal enum Type : int
	{
		Paint = 0,
		Fill = 1,
		Group = 2,
		Sticker = 3,
		Text = 4,
		Shape = 5,
	}

	private readonly PropertiesObject obj; //Field offset: 0x10
	public int id; //Field offset: 0x18
	public Type type; //Field offset: 0x1C
	public BlendType blendtype; //Field offset: 0x20
	public string name; //Field offset: 0x28
	public int opacity; //Field offset: 0x30
	public bool visible; //Field offset: 0x34
	[SerializeField]
	private int group; //Field offset: 0x38
	[SerializeField]
	private TexturePaintData paintData; //Field offset: 0x40
	public List<TexturePaintProperty> TexturePaintProperty; //Field offset: 0x48
	public Vector2 tiling; //Field offset: 0x50
	public Vector2 offset; //Field offset: 0x58
	public float rotation; //Field offset: 0x60
	public Vector3 decalnormal; //Field offset: 0x64
	public Vector3 decalsize; //Field offset: 0x70
	public float decalrotation; //Field offset: 0x7C
	public Vector3 decalposition; //Field offset: 0x80
	public Vector3 cameraposition; //Field offset: 0x8C
	public Vector3 cameradirection; //Field offset: 0x98
	public bool iso; //Field offset: 0xA4
	public float decalSizeAspectRatio; //Field offset: 0xA8
	[SerializeField]
	private bool isMaskSelected; //Field offset: 0xAC
	public Vector2[] wrapoffset; //Field offset: 0xB0
	private readonly List<TexturePaintLayer> childList; //Field offset: 0xB8
	public List<TexturePaintBitmap> bitmap; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly TexturePaintPropertyCollection <Properties>k__BackingField; //Field offset: 0xC8
	private TexturePaintLayer parent; //Field offset: 0xD0
	private int insertionIndex; //Field offset: 0xD8
	private float brightness; //Field offset: 0xDC
	private float contrast; //Field offset: 0xE0
	private float hue; //Field offset: 0xE4
	private float saturation; //Field offset: 0xE8
	private float lightness; //Field offset: 0xEC
	private float blurRadius; //Field offset: 0xF0
	private bool brightnessEnabled; //Field offset: 0xF4
	private bool hueEnabled; //Field offset: 0xF5
	private bool blurEnabled; //Field offset: 0xF6
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0xF8
	[SerializeField]
	private TexturePaintTextPayload textPayload; //Field offset: 0x100
	[SerializeField]
	private TexturePaintShapePayload shapePayload; //Field offset: 0x108
	[SerializeField]
	private TexturePaintParametricTransformPayload parametricPayload; //Field offset: 0x110

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public List<TexturePaintBitmap> Bitmaps
	{
		 get { } //Length: 8
	}

	public BlendType BlendType
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	internal bool BlurEnabled
	{
		internal get { } //Length: 8
		internal set { } //Length: 116
	}

	internal float BlurRadius
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	internal float Brightness
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	internal bool BrightnessEnabled
	{
		internal get { } //Length: 8
		internal set { } //Length: 116
	}

	public IList<TexturePaintLayer> Childs
	{
		 get { } //Length: 8
	}

	internal float Contrast
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	public int Group
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public bool HasMask
	{
		 get { } //Length: 74
	}

	internal float Hue
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	internal bool HueEnabled
	{
		internal get { } //Length: 8
		internal set { } //Length: 116
	}

	public bool IsMaskSelected
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool IsParametricLayer
	{
		 get { } //Length: 17
	}

	public bool IsVisible
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	internal float Lightness
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 97
	}

	[AffectsPainting2D]
	[AffectsSceneView]
	[UMProperty(Category = "Fill")]
	public Vector2 Offset
	{
		 get { } //Length: 19
		 set { } //Length: 117
	}

	public int Opacity
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	internal TexturePaintData PaintData
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public string ParametricChannel
	{
		 get { } //Length: 30
		 set { } //Length: 152
	}

	public Matrix4x4 ParametricContentToWorld
	{
		 get { } //Length: 72
		 set { } //Length: 167
	}

	public Vector2[] ParametricQuadCorners
	{
		 get { } //Length: 30
		 set { } //Length: 127
	}

	public internal TexturePaintLayer Parent
	{
		 get { } //Length: 8
		internal set { } //Length: 115
	}

	public ProjectionType ProjectionType
	{
		 get { } //Length: 140
		 set { } //Length: 71
	}

	public TexturePaintPropertyCollection Properties
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[AffectsPainting2D]
	[AffectsSceneView]
	[UMProperty(Category = "Fill")]
	[ValidationRange(0, 360)]
	public float Rotation
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	internal float Saturation
	{
		internal get { } //Length: 9
		internal set { } //Length: 116
	}

	public Vector2 ShapeAnchor
	{
		 get { } //Length: 44
		 set { } //Length: 132
	}

	public float ShapeCornerRadius
	{
		 get { } //Length: 31
		 set { } //Length: 128
	}

	public Vector2 ShapeCurrent
	{
		 get { } //Length: 44
		 set { } //Length: 132
	}

	public Color ShapeFillColor
	{
		 get { } //Length: 48
		 set { } //Length: 137
	}

	public ParametricShapeKind ShapeKind
	{
		 get { } //Length: 29
		 set { } //Length: 126
	}

	public int ShapeLineCap
	{
		 get { } //Length: 29
		 set { } //Length: 126
	}

	public Color ShapeStrokeColor
	{
		 get { } //Length: 48
		 set { } //Length: 137
	}

	public int ShapeStrokeStyle
	{
		 get { } //Length: 29
		 set { } //Length: 126
	}

	public float ShapeStrokeWidth
	{
		 get { } //Length: 31
		 set { } //Length: 128
	}

	[AffectsSceneView]
	[BaseEditor]
	[UMProperty(DisplayName = "Depth", Category = "Sticker")]
	[ValidationRange(0.01, 1000)]
	public float StickerDepth
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	[AffectsPainting2D]
	[AffectsSceneView]
	[BaseEditor]
	[UMProperty(DisplayName = "Height", Category = "Sticker", DefaultValue = 1)]
	[ValidationRange(0.001, 1000)]
	public float StickerHeight
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Direction", Category = "Sticker")]
	public Vector3 StickerNormal
	{
		 get { } //Length: 19
		 set { } //Length: 131
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Position", Category = "Sticker")]
	public Vector3 StickerPosition
	{
		 get { } //Length: 25
		 set { } //Length: 134
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Rotation", Category = "Sticker")]
	public float StickerRotation
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	[UMProperty(DisplayName = "Constrain Aspect Ratio", Category = "Sticker", DefaultValue = True)]
	public bool StickerSizeConstrainAspectRatio
	{
		 get { } //Length: 24
		 set { } //Length: 110
	}

	[AffectsPainting2D]
	[AffectsSceneView]
	[BaseEditor]
	[UMProperty(DisplayName = "Width", Category = "Sticker", DefaultValue = 1)]
	[ValidationRange(0.001, 1000)]
	public float StickerWidth
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public TextAnchor TextAlignment
	{
		 get { } //Length: 29
		 set { } //Length: 126
	}

	public bool TextBold
	{
		 get { } //Length: 30
		 set { } //Length: 128
	}

	public Vector4 TextBoxRect
	{
		 get { } //Length: 48
		 set { } //Length: 137
	}

	public Color TextColor
	{
		 get { } //Length: 48
		 set { } //Length: 137
	}

	public string TextContent
	{
		 get { } //Length: 30
		 set { } //Length: 137
	}

	public string TextFontIdentifier
	{
		 get { } //Length: 30
		 set { } //Length: 112
	}

	public int TextFontSize
	{
		 get { } //Length: 29
		 set { } //Length: 126
	}

	public bool TextItalic
	{
		 get { } //Length: 30
		 set { } //Length: 128
	}

	[AffectsPainting2D]
	[AffectsSceneView]
	[UMProperty(Category = "Fill")]
	public Vector2 Tiling
	{
		 get { } //Length: 19
		 set { } //Length: 117
	}

	public Vector2[] Wrapoffset
	{
		 get { } //Length: 8
		 set { } //Length: 115
	}

	public TexturePaintLayer() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	internal void AddProperty(TexturePaintChannel[] channels) { }

	private TexturePaintParametricTransformPayload EnsureParametricPayload() { }

	private TexturePaintShapePayload EnsureShapePayload() { }

	private TexturePaintTextPayload EnsureTextPayload() { }

	public List<TexturePaintBitmap> get_Bitmaps() { }

	public BlendType get_BlendType() { }

	internal bool get_BlurEnabled() { }

	internal float get_BlurRadius() { }

	internal float get_Brightness() { }

	internal bool get_BrightnessEnabled() { }

	public IList<TexturePaintLayer> get_Childs() { }

	internal float get_Contrast() { }

	public int get_Group() { }

	public bool get_HasMask() { }

	internal float get_Hue() { }

	internal bool get_HueEnabled() { }

	public bool get_IsMaskSelected() { }

	public bool get_IsParametricLayer() { }

	public bool get_IsVisible() { }

	internal float get_Lightness() { }

	public string get_Name() { }

	public Vector2 get_Offset() { }

	public int get_Opacity() { }

	internal TexturePaintData get_PaintData() { }

	public string get_ParametricChannel() { }

	public Matrix4x4 get_ParametricContentToWorld() { }

	public Vector2[] get_ParametricQuadCorners() { }

	public TexturePaintLayer get_Parent() { }

	public ProjectionType get_ProjectionType() { }

	[CompilerGenerated]
	public TexturePaintPropertyCollection get_Properties() { }

	public float get_Rotation() { }

	internal float get_Saturation() { }

	public Vector2 get_ShapeAnchor() { }

	public float get_ShapeCornerRadius() { }

	public Vector2 get_ShapeCurrent() { }

	public Color get_ShapeFillColor() { }

	public ParametricShapeKind get_ShapeKind() { }

	public int get_ShapeLineCap() { }

	public Color get_ShapeStrokeColor() { }

	public int get_ShapeStrokeStyle() { }

	public float get_ShapeStrokeWidth() { }

	public float get_StickerDepth() { }

	public float get_StickerHeight() { }

	public Vector3 get_StickerNormal() { }

	public Vector3 get_StickerPosition() { }

	public float get_StickerRotation() { }

	public bool get_StickerSizeConstrainAspectRatio() { }

	public float get_StickerWidth() { }

	public TextAnchor get_TextAlignment() { }

	public bool get_TextBold() { }

	public Vector4 get_TextBoxRect() { }

	public Color get_TextColor() { }

	public string get_TextContent() { }

	public string get_TextFontIdentifier() { }

	public int get_TextFontSize() { }

	public bool get_TextItalic() { }

	public Vector2 get_Tiling() { }

	public Vector2[] get_Wrapoffset() { }

	public RenderTexture GetBitmap(string channel) { }

	private TexturePaintProperty GetProperty(TexturePaintProperty property) { }

	internal void InsertProperty(int index, TexturePaintChannel channel, TexturePaintProperty property) { }

	internal void InsertProperty(int index, TexturePaintChannel channel) { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	public bool IsAncestorOf(TexturePaintLayer paintLayer) { }

	public bool IsChildOf(TexturePaintLayer paintLayer) { }

	public bool IsDescendantOf(TexturePaintLayer paintLayer) { }

	public bool IsParentOf(TexturePaintLayer paintLayer) { }

	public void MoveChild(int oldIndex, int newIndex) { }

	[OnPropertyChanged("Parent")]
	private void OnParentPropertyChanged() { }

	[OnPropertyChanging("Parent")]
	private void OnParentPropertyChanging() { }

	[OnPropertyValidate("Parent")]
	protected override void OnParentValidate(TexturePaintLayer value) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[OnPropertyChanged("StickerHeight")]
	private void OnStickerHeightPropertyChanged() { }

	[OnPropertyChanged("StickerWidth")]
	private void OnStickerWidthPropertyChanged() { }

	private void PaintProperty_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	internal void RemoveProperty(TexturePaintChannel[] channels) { }

	public void set_BlendType(BlendType value) { }

	internal void set_BlurEnabled(bool value) { }

	internal void set_BlurRadius(float value) { }

	internal void set_Brightness(float value) { }

	internal void set_BrightnessEnabled(bool value) { }

	internal void set_Contrast(float value) { }

	public void set_Group(int value) { }

	internal void set_Hue(float value) { }

	internal void set_HueEnabled(bool value) { }

	public void set_IsMaskSelected(bool value) { }

	public void set_IsVisible(bool value) { }

	internal void set_Lightness(float value) { }

	public void set_Name(string value) { }

	public void set_Offset(Vector2 value) { }

	public void set_Opacity(int value) { }

	internal void set_PaintData(TexturePaintData value) { }

	public void set_ParametricChannel(string value) { }

	public void set_ParametricContentToWorld(Matrix4x4 value) { }

	public void set_ParametricQuadCorners(Vector2[] value) { }

	internal void set_Parent(TexturePaintLayer value) { }

	public void set_ProjectionType(ProjectionType value) { }

	public void set_Rotation(float value) { }

	internal void set_Saturation(float value) { }

	public void set_ShapeAnchor(Vector2 value) { }

	public void set_ShapeCornerRadius(float value) { }

	public void set_ShapeCurrent(Vector2 value) { }

	public void set_ShapeFillColor(Color value) { }

	public void set_ShapeKind(ParametricShapeKind value) { }

	public void set_ShapeLineCap(int value) { }

	public void set_ShapeStrokeColor(Color value) { }

	public void set_ShapeStrokeStyle(int value) { }

	public void set_ShapeStrokeWidth(float value) { }

	public void set_StickerDepth(float value) { }

	public void set_StickerHeight(float value) { }

	public void set_StickerNormal(Vector3 value) { }

	public void set_StickerPosition(Vector3 value) { }

	public void set_StickerRotation(float value) { }

	public void set_StickerSizeConstrainAspectRatio(bool value) { }

	public void set_StickerWidth(float value) { }

	public void set_TextAlignment(TextAnchor value) { }

	public void set_TextBold(bool value) { }

	public void set_TextBoxRect(Vector4 value) { }

	public void set_TextColor(Color value) { }

	public void set_TextContent(string value) { }

	public void set_TextFontIdentifier(string value) { }

	public void set_TextFontSize(int value) { }

	public void set_TextItalic(bool value) { }

	public void set_Tiling(Vector2 value) { }

	public void set_Wrapoffset(Vector2[] value) { }

	public void SetParent(TexturePaintLayer parent, int insertionIndex) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

