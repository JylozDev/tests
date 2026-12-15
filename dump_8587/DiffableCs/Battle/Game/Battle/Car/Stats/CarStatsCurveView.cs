namespace Game.Battle.Car.Stats;

public class CarStatsCurveView : MonoBehaviour
{
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeField]
	protected Color _backgroundColor; //Field offset: 0x28
	private Texture2D _texture; //Field offset: 0x38
	private float _width; //Field offset: 0x40
	private float _height; //Field offset: 0x44
	private float _minX; //Field offset: 0x48
	private float _maxX; //Field offset: 0x4C
	private float _minY; //Field offset: 0x50
	private float _maxY; //Field offset: 0x54
	private float _zeroValueY; //Field offset: 0x58
	private bool _drawVerticalLines; //Field offset: 0x5C
	private bool _drawZeroValueY; //Field offset: 0x5D
	private Single[] _curvePoints; //Field offset: 0x60
	private int _curvePointsLength; //Field offset: 0x68
	private readonly List<ValueTuple`2<Single, Color>> _verticalMarks; //Field offset: 0x70

	public CarStatsCurveView() { }

	public void AddVerticalMark(float curveValue, Color color) { }

	public void ClearCurve() { }

	public void ClearMarks() { }

	private void DestroyTexture() { }

	public void DrawGraph() { }

	private void DrawLine(Texture2D texture, Vector2 p1, Vector2 p2, Color color) { }

	public void Initialize(int width, int height, float minX, float maxX, float minY, float maxY, float zeroValueY, bool drawVerticalLines, bool drawZeroValueY) { }

	private void OnDestroy() { }

	public void SetCurve(Curve curve) { }

	public void SetCurve(Single[] curvePoints, int curvePointsLength) { }

	private void UpdateCapacity(int newCapacity) { }

}

