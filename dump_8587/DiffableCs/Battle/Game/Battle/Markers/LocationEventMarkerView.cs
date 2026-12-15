namespace Game.Battle.Markers;

public class LocationEventMarkerView : MarkerView
{
	private enum IconType : int
	{
		CargoDeliveryTake = 0,
		CargoDeliveryPut = 1,
		TakeCargo = 2,
		UnlockContainer = 3,
	}

	[SerializeField]
	private StateGroup _preparingState; //Field offset: 0xD8
	[SerializeField]
	private Image _preparingTimer; //Field offset: 0xE0
	[SerializeField]
	private StateSpriteImage _icon; //Field offset: 0xE8
	private bool _isPreparing; //Field offset: 0xF0

	public LocationEventMarkerView() { }

	public void SetIcon(Marker markerType, bool isCargoAtPosition) { }

	public void SetPreparingState(bool isPreparing) { }

	public void UpdateTimer(float fillAmount) { }

}

