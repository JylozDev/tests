namespace Game.Global.ModalDialog;

public class MinMaxSliderView : SliderView
{
	[SerializeField]
	private LocalizeStringEvent _minLabel; //Field offset: 0x40
	[SerializeField]
	private LocalizeStringEvent _maxLabel; //Field offset: 0x48

	public MinMaxSliderView() { }

	public void SetDescriptions(IText minLabel, IText maxLabel) { }

	public void SetMinMaxValues(float min, float max) { }

}

