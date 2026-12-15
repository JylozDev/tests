//Type is in global namespace

public class PingMarkerView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private MarkerView <MarkerView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private RectTransform _iconRectTransform; //Field offset: 0x28
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x30
	[SerializeField]
	private GraphicsPalette _linePalette; //Field offset: 0x38
	[SerializeField]
	private Image _line; //Field offset: 0x40

	public private MarkerView MarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PingMarkerView() { }

	[CompilerGenerated]
	public MarkerView get_MarkerView() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MarkerView(MarkerView value) { }

	public void SetLine(float curY, float rotation) { }

	public void SetLineColor(PaletteColor color) { }

	public void UnsetLine() { }

}

