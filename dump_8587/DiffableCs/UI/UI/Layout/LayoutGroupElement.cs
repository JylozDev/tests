namespace UI.Layout;

public class LayoutGroupElement : MonoBehaviour, ILayoutGroup, ILayoutController, ILayoutElement
{
	internal enum LayoutGroupElementAlignment : int
	{
		Undefined = 0,
		UpperLeft = 1,
		MiddleCenter = 2,
		LowerRight = 3,
		Stretch = 4,
	}

	private enum LayoutGroupElementAxis : int
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x20
	[SerializeField]
	private LayoutGroupElementAxis _axis; //Field offset: 0x24
	[SerializeField]
	private LayoutGroupElementAlignment _childAlignment; //Field offset: 0x28
	[SerializeField]
	private bool _reverseArrangement; //Field offset: 0x2C
	[SerializeField]
	private float _spacing; //Field offset: 0x30
	[SerializeField]
	private RectOffset _padding; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private bool _withMaxWidth; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private float _maxWidth; //Field offset: 0x44
	[HideInInspector]
	[SerializeField]
	private bool _withMaxHeight; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private float _maxHeight; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly HashSet<RectTransform> <RectTransforms>k__BackingField; //Field offset: 0x50
	private bool _disableOnNextUpdate; //Field offset: 0x58
	private RectTransform _rect; //Field offset: 0x60
	private Nullable<Single> _cachedMinWidth; //Field offset: 0x68
	private Nullable<Single> _cachedPreferredWidth; //Field offset: 0x70
	private Nullable<Single> _cachedFlexibleWidth; //Field offset: 0x78
	private Nullable<Single> _cachedMinHeight; //Field offset: 0x80
	private Nullable<Single> _cachedPreferredHeight; //Field offset: 0x88
	private Nullable<Single> _cachedFlexibleHeight; //Field offset: 0x90

	public LayoutGroupElementAlignment ChildAlignment
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public override float flexibleHeight
	{
		 get { } //Length: 235
	}

	public override float flexibleWidth
	{
		 get { } //Length: 223
	}

	public override int layoutPriority
	{
		 get { } //Length: 3
	}

	public float MaxWidth
	{
		 get { } //Length: 21
	}

	public override float minHeight
	{
		 get { } //Length: 235
	}

	public override float minWidth
	{
		 get { } //Length: 223
	}

	public RectOffset Padding
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public override float preferredHeight
	{
		 get { } //Length: 235
	}

	public override float preferredWidth
	{
		 get { } //Length: 223
	}

	private RectTransform RectTransform
	{
		private get { } //Length: 207
	}

	private HashSet<RectTransform> RectTransforms
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public bool ReverseArrangement
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float Spacing
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public LayoutGroupElement() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	private void ClearCache() { }

	public LayoutGroupElementAlignment get_ChildAlignment() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override int get_layoutPriority() { }

	public float get_MaxWidth() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public RectOffset get_Padding() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	private RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private HashSet<RectTransform> get_RectTransforms() { }

	public bool get_ReverseArrangement() { }

	public float get_Spacing() { }

	private float GetChildrenLayoutSizeAcross(LayoutGroupElementAxis axis, Func<RectTransform, Int32, Single> getLayoutSize) { }

	private float GetChildrenLayoutSizeAlong(LayoutGroupElementAxis axis, Func<RectTransform, Int32, Single> getLayoutSize) { }

	private float GetPaddingByAxis(LayoutGroupElementAxis axis) { }

	private float GetSelfLayoutSize(LayoutGroupElementAxis axis, Func<RectTransform, Int32, Single> getLayoutSize) { }

	private void LateUpdate() { }

	private void OnValidate() { }

	public void set_ChildAlignment(LayoutGroupElementAlignment value) { }

	public void set_Padding(RectOffset value) { }

	public void set_ReverseArrangement(bool value) { }

	public void set_Spacing(float value) { }

	private void SetChildPositionAndSizeAlongAxis(RectTransform child, LayoutGroupElementAxis axis, float position, float size) { }

	private void SetChildrenPositionsAndSizesAcross(LayoutGroupElementAxis axis) { }

	private void SetChildrenPositionsAndSizesAlong(LayoutGroupElementAxis axis) { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

	private void Update() { }

	private void UpdateChildrenCollection() { }

	private void UpdateSelfSize() { }

}

