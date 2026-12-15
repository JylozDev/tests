namespace Game.Global.ModalDialog;

public class TimeSliderView : MinMaxSliderView
{
	[SerializeField]
	private LocalizeStringEvent _currentValueLabel; //Field offset: 0x50

	public TimeSliderView() { }

	public void SetCurrentValueLabel(IText currentValue) { }

}

