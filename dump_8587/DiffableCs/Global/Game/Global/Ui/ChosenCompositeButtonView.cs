namespace Game.Global.UI;

public class ChosenCompositeButtonView : CompositeButtonView
{
	[SerializeField]
	private Animator _animator; //Field offset: 0x30
	[SerializeField]
	private Image _image; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <ContentIndicatorView>k__BackingField; //Field offset: 0x48
	private bool _isSelected; //Field offset: 0x50

	public private NewContentIndicatorView ContentIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ChosenCompositeButtonView() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_ContentIndicatorView() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_ContentIndicatorView(NewContentIndicatorView value) { }

	public void SetSelected(bool value) { }

	public void SetVisual(Sprite sprite) { }

	public void SetVisual(LocalizedString localizedString) { }

	public void SetVisualPlacement(Vector2 sizeDelta, Vector2 pivot, Vector2 anchoredPosition) { }

	public void UnsetVisual() { }

}

