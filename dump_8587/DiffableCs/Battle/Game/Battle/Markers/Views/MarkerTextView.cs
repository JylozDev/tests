namespace Game.Battle.Markers.Views;

public abstract class MarkerTextView : MonoBehaviour
{

	protected MarkerTextView() { }

	public abstract void SetColor(Color value) { }

	public abstract void SetText(string text) { }

	public abstract void SetText(LocalizedString localizedText) { }

}

