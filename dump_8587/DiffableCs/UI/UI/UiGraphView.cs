namespace UI;

[HelpURL("https://confluence.i.kefir.games/display/TPSO/UI+Graph+View")]
public class UiGraphView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ButtonView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private UiGraphGridView <GridView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private UiGraphLineView <LineView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private UiGraphTooltipView <TooltipView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Vector2 <ScrollValue>k__BackingField; //Field offset: 0x48

	public private PointerButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private UiGraphGridView GridView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private UiGraphLineView LineView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollRect ScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 ScrollValue
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private UiGraphTooltipView TooltipView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UiGraphView() { }

	[CompilerGenerated]
	public PointerButtonView get_ButtonView() { }

	[CompilerGenerated]
	public UiGraphGridView get_GridView() { }

	[CompilerGenerated]
	public UiGraphLineView get_LineView() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	[CompilerGenerated]
	public Vector2 get_ScrollValue() { }

	[CompilerGenerated]
	public UiGraphTooltipView get_TooltipView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnScroll(Vector2 value) { }

	public void RebuildLayout() { }

	[CompilerGenerated]
	private void set_ButtonView(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_GridView(UiGraphGridView value) { }

	[CompilerGenerated]
	private void set_LineView(UiGraphLineView value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_ScrollValue(Vector2 value) { }

	[CompilerGenerated]
	private void set_TooltipView(UiGraphTooltipView value) { }

	public void SetHorizontalAxis(long min, long max, long interval, long highlightedInterval = 0) { }

	public void SetLabels(List<AxisLabel> horizontalLabels, List<AxisLabel> verticalLabels) { }

	public void SetPoints(List<Point> points) { }

	public void SetVerticalAxis(long min, long max, long interval, long highlightedInterval = 0) { }

}

