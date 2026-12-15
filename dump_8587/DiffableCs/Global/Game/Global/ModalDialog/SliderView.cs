namespace Game.Global.ModalDialog;

public class SliderView : MonoBehaviour
{
	[SerializeField]
	protected Slider _slider; //Field offset: 0x20
	[SerializeField]
	public PointerHoverButtonView ButtonSlider; //Field offset: 0x28
	private UnityAction<Single> _onValueChangedUnityAction; //Field offset: 0x30
	private int _min; //Field offset: 0x38
	private int _max; //Field offset: 0x3C

	public Slider Slider
	{
		 get { } //Length: 5
	}

	public int SliderValue
	{
		 get { } //Length: 179
		 set { } //Length: 201
	}

	public SliderView() { }

	private void Awake() { }

	public Slider get_Slider() { }

	public int get_SliderValue() { }

	private void OnDestroy() { }

	private void OnValueChangedHandler(float sliderValue) { }

	public void set_SliderValue(int value) { }

	public void SetSliderValues(int min, int max, int value) { }

}

