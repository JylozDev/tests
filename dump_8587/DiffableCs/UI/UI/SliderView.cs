namespace UI;

public class SliderView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public Action<Single> ValueChanged; //Field offset: 0x20
	[SerializeField]
	private Slider _slider; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x30
	[SerializeField]
	private StateGroup _interactableStateGroup; //Field offset: 0x38
	private string _format; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsTouch>k__BackingField; //Field offset: 0x48

	public private bool IsTouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float Value
	{
		 get { } //Length: 42
	}

	public SliderView() { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_IsTouch() { }

	public float get_Value() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	private void OnValueChanged(float value) { }

	[CompilerGenerated]
	private void set_IsTouch(bool value) { }

	public void SetFormat(string format) { }

	public void SetInteractable(bool isInteractable) { }

	public void SetMaxValue(float value) { }

	public void SetMinValue(float value) { }

	public void SetValue(float value) { }

	private void TrySetText(float value) { }

}

