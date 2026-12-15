namespace Game.Battle;

public class LocationBorderExitSnackbarView : MonoBehaviour
{
	private const string _distanceKey = "distance"; //Field offset: 0x0
	private const int _notVisible = 1; //Field offset: 0x0
	private const int _visible = 0; //Field offset: 0x0
	[SerializeField]
	private StateElementBase _visibleState; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _text; //Field offset: 0x28
	[SerializeField]
	private Animation _showAnimation; //Field offset: 0x30
	private Variable<Int32> _distance; //Field offset: 0x38

	public LocationBorderExitSnackbarView() { }

	private void OnDisable() { }

	public void SetDistance(float distance) { }

	public void SetVisible(bool isVisible) { }

	private void StartAnimation() { }

	private void StopAnimation() { }

}

