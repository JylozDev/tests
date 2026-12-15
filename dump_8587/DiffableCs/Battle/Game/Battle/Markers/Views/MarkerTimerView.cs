namespace Game.Battle.Markers.Views;

public abstract class MarkerTimerView : MonoBehaviour
{

	protected MarkerTimerView() { }

	public abstract void SetColor(Color value) { }

	public abstract void SetTime(long timeMs) { }

}

