namespace Kefir.LayoutWrap;

public class ContentSizeFitterWrap : UIBehaviour, ILayoutSelfController, ILayoutController, IResetWrap
{
	internal enum FitMode : int
	{
		Unconstrained = 0,
		MinSize = 1,
		PreferredSize = 2,
		MaxSize = 3,
		MinimalPreferredSize = 4,
	}

	[SerializeField]
	private bool _useInPlayMode; //Field offset: 0x20
	private bool _disableOnNextUpdate; //Field offset: 0x21
	[SerializeField]
	protected FitMode m_HorizontalFit; //Field offset: 0x24
	[SerializeField]
	protected FitMode m_VerticalFit; //Field offset: 0x28
	private RectTransform m_Rect; //Field offset: 0x30

	public FitMode horizontalFit
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	private RectTransform rectTransform
	{
		private get { } //Length: 141
	}

	public FitMode verticalFit
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public ContentSizeFitterWrap() { }

	public FitMode get_horizontalFit() { }

	private RectTransform get_rectTransform() { }

	public FitMode get_verticalFit() { }

	private void HandleSelfFittingAlongAxis(int axis) { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public override void Reset() { }

	public void set_horizontalFit(FitMode value) { }

	public void set_verticalFit(FitMode value) { }

	protected void SetDirty() { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

	private void Update() { }

}

