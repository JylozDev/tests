namespace UI;

[AddComponentMenu("UI/Sliced Filled Image", 11)]
[RequireComponent(typeof(CanvasRenderer))]
public class SlicedFilledImage : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
{
	internal enum FillDirection : int
	{
		Right = 0,
		Left = 1,
		Up = 2,
		Down = 3,
	}

	private static class SetPropertyUtility
	{

		public static bool SetClass(ref T currentValue, T newValue) { }

		public static bool SetStruct(ref T currentValue, T newValue) { }

	}

	private static readonly Vector3[] _vertices; //Field offset: 0x0
	private static readonly Vector2[] _uvs; //Field offset: 0x8
	private static readonly Vector2[] _slicedVertices; //Field offset: 0x10
	private static readonly Vector2[] _slicedUVs; //Field offset: 0x18
	private static readonly List<SlicedFilledImage> _trackedTexturelessImages; //Field offset: 0x20
	private static bool _initialized; //Field offset: 0x28
	[SerializeField]
	private Sprite _sprite; //Field offset: 0xE0
	[SerializeField]
	private FillDirection _fillDirection; //Field offset: 0xE8
	[Range(0, 1)]
	[SerializeField]
	private float _fillAmount; //Field offset: 0xEC
	[SerializeField]
	private bool _fillCenter; //Field offset: 0xF0
	[SerializeField]
	private float _pixelsPerUnitMultiplier; //Field offset: 0xF4
	private Sprite _overrideSprite; //Field offset: 0xF8
	[CompilerGenerated]
	private float <alphaHitTestMinimumThreshold>k__BackingField; //Field offset: 0x100
	private bool _tracked; //Field offset: 0x104

	private Sprite activeSprite
	{
		private get { } //Length: 122
	}

	public float alphaHitTestMinimumThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public float fillAmount
	{
		 get { } //Length: 9
		 set { } //Length: 133
	}

	public bool fillCenter
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	public FillDirection fillDirection
	{
		 get { } //Length: 7
		 set { } //Length: 101
	}

	public bool hasBorder
	{
		 get { } //Length: 211
	}

	public virtual Texture mainTexture
	{
		 get { } //Length: 394
	}

	public virtual Material material
	{
		 get { } //Length: 308
		 set { } //Length: 8
	}

	public Sprite overrideSprite
	{
		 get { } //Length: 7
		 set { } //Length: 113
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 255
	}

	public float pixelsPerUnitMultiplier
	{
		 get { } //Length: 9
		 set { } //Length: 23
	}

	public Sprite sprite
	{
		 get { } //Length: 8
		 set { } //Length: 113
	}

	private override float UnityEngine.UI.ILayoutElement.flexibleHeight
	{
		private get { } //Length: 9
	}

	private override float UnityEngine.UI.ILayoutElement.flexibleWidth
	{
		private get { } //Length: 9
	}

	private override int UnityEngine.UI.ILayoutElement.layoutPriority
	{
		private get { } //Length: 3
	}

	private override float UnityEngine.UI.ILayoutElement.minHeight
	{
		private get { } //Length: 4
	}

	private override float UnityEngine.UI.ILayoutElement.minWidth
	{
		private get { } //Length: 4
	}

	private override float UnityEngine.UI.ILayoutElement.preferredHeight
	{
		private get { } //Length: 165
	}

	private override float UnityEngine.UI.ILayoutElement.preferredWidth
	{
		private get { } //Length: 165
	}

	private static SlicedFilledImage() { }

	protected SlicedFilledImage() { }

	private void GenerateFilledSprite(VertexHelper vh, Vector4 vertices, Vector4 uvs, float fillAmount) { }

	private void GenerateSlicedFilledSprite(VertexHelper vh) { }

	private Sprite get_activeSprite() { }

	[CompilerGenerated]
	public float get_alphaHitTestMinimumThreshold() { }

	public float get_fillAmount() { }

	public bool get_fillCenter() { }

	public FillDirection get_fillDirection() { }

	public bool get_hasBorder() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public Sprite get_overrideSprite() { }

	public float get_pixelsPerUnit() { }

	public float get_pixelsPerUnitMultiplier() { }

	public Sprite get_sprite() { }

	private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	private static void RebuildImage(SpriteAtlas spriteAtlas) { }

	[CompilerGenerated]
	public void set_alphaHitTestMinimumThreshold(float value) { }

	public void set_fillAmount(float value) { }

	public void set_fillCenter(bool value) { }

	public void set_fillDirection(FillDirection value) { }

	public virtual void set_material(Material value) { }

	public void set_overrideSprite(Sprite value) { }

	public void set_pixelsPerUnitMultiplier(float value) { }

	public void set_sprite(Sprite value) { }

	private void TrackImage() { }

	private override bool UnityEngine.ICanvasRaycastFilter.IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private override void UnityEngine.UI.ILayoutElement.CalculateLayoutInputHorizontal() { }

	private override void UnityEngine.UI.ILayoutElement.CalculateLayoutInputVertical() { }

	private override float UnityEngine.UI.ILayoutElement.get_flexibleHeight() { }

	private override float UnityEngine.UI.ILayoutElement.get_flexibleWidth() { }

	private override int UnityEngine.UI.ILayoutElement.get_layoutPriority() { }

	private override float UnityEngine.UI.ILayoutElement.get_minHeight() { }

	private override float UnityEngine.UI.ILayoutElement.get_minWidth() { }

	private override float UnityEngine.UI.ILayoutElement.get_preferredHeight() { }

	private override float UnityEngine.UI.ILayoutElement.get_preferredWidth() { }

	private void UnTrackImage() { }

	protected virtual void UpdateMaterial() { }

}

