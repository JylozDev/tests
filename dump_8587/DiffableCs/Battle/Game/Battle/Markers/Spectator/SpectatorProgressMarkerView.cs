namespace Game.Battle.Markers.Spectator;

public class SpectatorProgressMarkerView : MonoBehaviour
{
	private const float _signalThreshold = 0,9; //Field offset: 0x0
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeField]
	private StateGroup _iconState; //Field offset: 0x28
	[SerializeField]
	private StateGroup _stateGroupProgress; //Field offset: 0x30
	private SpectatorProgressState _progressState; //Field offset: 0x38
	private float _progress; //Field offset: 0x3C

	public SpectatorProgressMarkerView() { }

	public void ResetView() { }

	public void SetProgress(float progress) { }

	public void SetState(SpectatorState state) { }

	private void UpdateProgressState() { }

}

