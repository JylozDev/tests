namespace Game.Battle.Ui;

public class IndicatorTransformsView : MonoBehaviour
{
	[SerializeField]
	private RectTransform[] _indicatorTransforms; //Field offset: 0x20
	[SerializeField]
	public float dispersionFactor; //Field offset: 0x28
	[SerializeField]
	private List<Image> _images; //Field offset: 0x30

	public IndicatorTransformsView() { }

	public void SetColor(Color color) { }

	public void SetDispersion(float dispersion) { }

}

