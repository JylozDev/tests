namespace Game.Global.ModalDialog.Views;

public class SliderTextView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _leftText; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _rightText; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _middleText; //Field offset: 0x30

	public SliderTextView() { }

	public void SetMaxValue(string value) { }

	public void SetMinValue(string value) { }

	public void SetValue(string value) { }

}

