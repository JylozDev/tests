namespace Game.Battle.Markers.Spectator;

public class SpectatorMarkerView : MarkerView
{
	[SerializeField]
	private SpectatorIconMarkerView _iconMarkerView; //Field offset: 0xD8
	[SerializeField]
	private SpectatorProgressMarkerView _progressMarkerView; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private EnumStateElement<SpectatorState> _spectatorStateElement; //Field offset: 0xE8
	[SerializeField]
	private float _scaleDistance; //Field offset: 0xF0
	[SerializeField]
	private float _minScale; //Field offset: 0xF4
	[SerializeField]
	private float _maxScale; //Field offset: 0xF8
	private SpectatorState _spectatorState; //Field offset: 0xFC
	private bool _isInScreen; //Field offset: 0x100
	private bool _isProgressFinished; //Field offset: 0x101

	public SpectatorMarkerView() { }

	private void ActivateRequiredMarker() { }

	public void ResetView() { }

	public void SetIsInScreen(bool state) { }

	public void SetProgress(float progress, bool isFinished) { }

	public void SetScaleByDistance(float distance) { }

	public void SetSpectatorState(SpectatorState state) { }

}

