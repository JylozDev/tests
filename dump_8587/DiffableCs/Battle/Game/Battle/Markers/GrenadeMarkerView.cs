namespace Game.Battle.Markers;

public class GrenadeMarkerView : MarkerView
{
	[SerializeField]
	private GameObject _inScreenView; //Field offset: 0xD8
	[SerializeField]
	private GameObject _outScreenView; //Field offset: 0xE0
	private bool _isInScreen; //Field offset: 0xE8

	public GrenadeMarkerView() { }

	private void ActivateRequiredMarker() { }

	public void SetIsInScreen(bool state) { }

	private void Start() { }

}

