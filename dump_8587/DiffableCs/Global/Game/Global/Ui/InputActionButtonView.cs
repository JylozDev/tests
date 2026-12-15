namespace Game.Global.UI;

[RequireComponent(typeof(Button))]
public class InputActionButtonView : OnScreenControl, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[InputControl(layout = "Button")]
	[SerializeField]
	private string _inputControlPath; //Field offset: 0x38
	[SerializeField]
	private Button _button; //Field offset: 0x40
	[SerializeField]
	private bool _holdInteractionMode; //Field offset: 0x48

	protected virtual string controlPathInternal
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public InputActionButtonView() { }

	private bool CanPress() { }

	protected virtual string get_controlPathInternal() { }

	private void OnButtonClicked() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	protected virtual void set_controlPathInternal(string value) { }

}

