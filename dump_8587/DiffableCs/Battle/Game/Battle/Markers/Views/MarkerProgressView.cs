namespace Game.Battle.Markers.Views;

public abstract class MarkerProgressView : MonoBehaviour
{

	protected MarkerProgressView() { }

	public abstract void SetColor(Color value) { }

	public abstract void SetProgress(float value) { }

}

