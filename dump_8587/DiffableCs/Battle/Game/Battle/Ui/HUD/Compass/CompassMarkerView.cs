namespace Game.Battle.Ui.HUD.Compass;

public class CompassMarkerView : MonoBehaviour
{
	[SerializeField]
	protected RectTransform _rect; //Field offset: 0x20
	[SerializeField]
	protected RectTransform _rectForScale; //Field offset: 0x28
	[SerializeField]
	protected Graphic _graphic; //Field offset: 0x30
	private Nullable<Single> _anchoredPositionY; //Field offset: 0x38

	public CompassMarkerView() { }

	public void SetAlpha(float alpha) { }

	public void SetColor(PaletteColor color) { }

	public void SetPosition(float x) { }

	public void SetScale(float scale) { }

}

