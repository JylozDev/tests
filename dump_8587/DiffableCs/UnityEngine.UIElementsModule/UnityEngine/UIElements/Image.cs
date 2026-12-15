namespace UnityEngine.UIElements;

public class Image : VisualElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlFactory : UxmlFactory<Image, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlTraits : UxmlTraits
	{

		public UxmlTraits() { }

	}

	internal static readonly BindingId sourceProperty; //Field offset: 0x0
	internal static readonly BindingId imageProperty; //Field offset: 0x98
	internal static readonly BindingId spriteProperty; //Field offset: 0x130
	internal static readonly BindingId vectorImageProperty; //Field offset: 0x1C8
	internal static readonly BindingId sourceRectProperty; //Field offset: 0x260
	internal static readonly BindingId uvProperty; //Field offset: 0x2F8
	internal static readonly BindingId scaleModeProperty; //Field offset: 0x390
	internal static readonly BindingId tintColorProperty; //Field offset: 0x428
	public static readonly string ussClassName; //Field offset: 0x4C0
	private static CustomStyleProperty<Texture2D> s_ImageProperty; //Field offset: 0x4C8
	private static CustomStyleProperty<Sprite> s_SpriteProperty; //Field offset: 0x4D0
	private static CustomStyleProperty<VectorImage> s_VectorImageProperty; //Field offset: 0x4D8
	private static CustomStyleProperty<String> s_ScaleModeProperty; //Field offset: 0x4E0
	private static CustomStyleProperty<Color> s_TintColorProperty; //Field offset: 0x4E8
	private ScaleMode m_ScaleMode; //Field offset: 0x2C8
	private object m_Image; //Field offset: 0x2D0
	private Rect m_UV; //Field offset: 0x2D8
	private Color m_TintColor; //Field offset: 0x2E8
	internal bool m_ImageIsInline; //Field offset: 0x2F8
	internal bool m_ScaleModeIsInline; //Field offset: 0x2F9
	internal bool m_TintColorIsInline; //Field offset: 0x2FA

	[CreateProperty]
	public Texture image
	{
		 get { } //Length: 117
		 set { } //Length: 271
	}

	[CreateProperty]
	public ScaleMode scaleMode
	{
		 get { } //Length: 7
		 set { } //Length: 33
	}

	[CreateProperty]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal object source
	{
		internal get { } //Length: 8
		internal set { } //Length: 496
	}

	[CreateProperty]
	public Rect sourceRect
	{
		 get { } //Length: 37
		 set { } //Length: 455
	}

	[CreateProperty]
	public Sprite sprite
	{
		 get { } //Length: 71
		 set { } //Length: 271
	}

	[CreateProperty]
	public Color tintColor
	{
		 get { } //Length: 14
		 set { } //Length: 152
	}

	[CreateProperty]
	public Rect uv
	{
		 get { } //Length: 14
		 set { } //Length: 248
	}

	[CreateProperty]
	public VectorImage vectorImage
	{
		 get { } //Length: 71
		 set { } //Length: 271
	}

	private static Image() { }

	public Image() { }

	private void CalculateUV(Rect srcRect) { }

	private void ClearProperty() { }

	protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	public Texture get_image() { }

	public ScaleMode get_scaleMode() { }

	internal object get_source() { }

	public Rect get_sourceRect() { }

	public Sprite get_sprite() { }

	public Color get_tintColor() { }

	public Rect get_uv() { }

	public VectorImage get_vectorImage() { }

	private Rect GetSourceRect() { }

	private Vector2 GetTextureDisplaySize(Sprite sprite) { }

	private Vector2 GetTextureDisplaySize(Texture texture) { }

	private void OnCustomStyleResolved(CustomStyleResolvedEvent e) { }

	private void OnGenerateVisualContent(MeshGenerationContext mgc) { }

	private void ReadCustomProperties(ICustomStyle customStyleProvider) { }

	public void set_image(Texture value) { }

	public void set_scaleMode(ScaleMode value) { }

	internal void set_source(object value) { }

	public void set_sourceRect(Rect value) { }

	public void set_sprite(Sprite value) { }

	public void set_tintColor(Color value) { }

	public void set_uv(Rect value) { }

	public void set_vectorImage(VectorImage value) { }

	private void SetCustomProperty(object value, BindingId binding) { }

	private void SetInlineProperty(object value, BindingId binding) { }

	private void SetScaleMode(ScaleMode mode) { }

	private void SetTintColor(Color color) { }

}

