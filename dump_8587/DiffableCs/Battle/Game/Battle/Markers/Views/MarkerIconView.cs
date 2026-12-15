namespace Game.Battle.Markers.Views;

public abstract class MarkerIconView : MonoBehaviour
{

	protected MarkerIconView() { }

	public abstract void SetColor(Color value) { }

	public abstract void SetIcon(Sprite value, PaletteColor color) { }

	public abstract void SetIcon(Sprite value) { }

}

