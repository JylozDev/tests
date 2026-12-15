namespace UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class SizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController, ILayoutElement, ILayoutIgnorer
{
	[SerializeField]
	private FitMode _horizontalFit; //Field offset: 0x20
	[SerializeField]
	private FitMode _verticalFit; //Field offset: 0x24
	[SerializeField]
	private RectTransform[] _sourceRectTransforms; //Field offset: 0x28
	[SerializeField]
	private float _minSize; //Field offset: 0x30
	[SerializeField]
	private bool _ignoreLayout; //Field offset: 0x34
	private bool _isDirty; //Field offset: 0x35
	private RectTransform _rt; //Field offset: 0x38
	private DrivenRectTransformTracker _tracker; //Field offset: 0x40
	[CompilerGenerated]
	private float <minWidth>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private float <preferredWidth>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <minHeight>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private float <preferredHeight>k__BackingField; //Field offset: 0x50

	public override float flexibleHeight
	{
		 get { } //Length: 9
	}

	public override float flexibleWidth
	{
		 get { } //Length: 9
	}

	public override bool ignoreLayout
	{
		 get { } //Length: 5
	}

	public override int layoutPriority
	{
		 get { } //Length: 6
	}

	public private override float minHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float minWidth
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float preferredHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float preferredWidth
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private RectTransform RectTransform
	{
		private get { } //Length: 99
	}

	public SizeFitter() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override bool get_ignoreLayout() { }

	public override int get_layoutPriority() { }

	[CompilerGenerated]
	public override float get_minHeight() { }

	[CompilerGenerated]
	public override float get_minWidth() { }

	[CompilerGenerated]
	public override float get_preferredHeight() { }

	[CompilerGenerated]
	public override float get_preferredWidth() { }

	private RectTransform get_RectTransform() { }

	private void HandleSelfFittingAlongAxis(int axis) { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	private void set_minHeight(float value) { }

	[CompilerGenerated]
	private void set_minWidth(float value) { }

	[CompilerGenerated]
	private void set_preferredHeight(float value) { }

	[CompilerGenerated]
	private void set_preferredWidth(float value) { }

	private void SetDirty() { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

}

