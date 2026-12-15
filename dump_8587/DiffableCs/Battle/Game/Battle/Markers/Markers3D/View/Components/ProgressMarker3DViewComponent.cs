namespace Game.Battle.Markers.Markers3D.View.Components;

public class ProgressMarker3DViewComponent : MarkerProgressView
{
	[SerializeField]
	private Image _progressBar; //Field offset: 0x20

	public ProgressMarker3DViewComponent() { }

	public virtual void SetColor(Color value) { }

	public virtual void SetProgress(float value) { }

}

