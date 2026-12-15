namespace UI;

public class ClickButtonView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Button _button; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _localize; //Field offset: 0x28
	private bool _isHover; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x31

	public bool IsClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsInteractable
	{
		 get { } //Length: 30
	}

	public ClickButtonView() { }

	[CompilerGenerated]
	public bool get_IsClicked() { }

	public bool get_IsInteractable() { }

	private void LateUpdate() { }

	private void OnButtonClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	[CompilerGenerated]
	protected void set_IsClicked(bool value) { }

	public void SetEnabled(bool isEnabled) { }

	public void SetInteractable(bool isInteractable, bool instantly = false) { }

	public void SetLocalize(LocalizedString localizedString) { }

}

