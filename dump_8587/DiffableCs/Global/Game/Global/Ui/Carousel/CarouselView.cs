namespace Game.Global.UI.Carousel;

public class CarouselView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <Title>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <PageIndicatorsContainer>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Image _image; //Field offset: 0x30
	[SerializeField]
	private Image _previousImage; //Field offset: 0x38

	public private RectTransform PageIndicatorsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<LocalizedString> Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarouselView() { }

	[CompilerGenerated]
	public RectTransform get_PageIndicatorsContainer() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_Title() { }

	[CompilerGenerated]
	private void set_PageIndicatorsContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_Title(TextLabel<LocalizedString> value) { }

	private static void SetAlpha(Graphic graphic, float alpha) { }

	public void SetImage(Sprite sprite) { }

	public void SetSwitchProgress(float progress) { }

	public void SetVisible(bool isVisible) { }

	public void StartSwitch() { }

}

