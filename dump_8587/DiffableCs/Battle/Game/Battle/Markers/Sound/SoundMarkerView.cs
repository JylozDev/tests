namespace Game.Battle.Markers.Sound;

public class SoundMarkerView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private MarkerView <MarkerView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private RectTransform _content; //Field offset: 0x28
	[SerializeField]
	private RectTransform _icon; //Field offset: 0x30
	[SerializeField]
	private List<GraphicsPalette> _paletteElements; //Field offset: 0x38

	public private MarkerView MarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SoundMarkerView() { }

	[CompilerGenerated]
	public MarkerView get_MarkerView() { }

	public override void ResetOnDisposeContent() { }

	public void ResetView() { }

	[CompilerGenerated]
	private void set_MarkerView(MarkerView value) { }

	public void SetColor(PaletteColor color) { }

	public void SetIconRotation(float rotation) { }

	public void SetRadiusOffset(float offset, float angle) { }

}

