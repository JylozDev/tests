namespace Game.Global.UI.Tooltip;

public class DamageDistanceGraphView : MonoBehaviour
{
	[Header("Шаг между сепараторами")]
	[SerializeField]
	private int _separatorStep; //Field offset: 0x20
	[Header("Скалирование графика относительно его бекграунда")]
	[SerializeField]
	private Vector2 _indentGraphPercent; //Field offset: 0x24
	[SerializeField]
	private RectTransform _container; //Field offset: 0x30
	[SerializeField]
	private RectTransform[] _separators; //Field offset: 0x38
	[SerializeField]
	private RectTransform[] _lines; //Field offset: 0x40
	[SerializeField]
	private RectTransform[] _dots; //Field offset: 0x48
	[SerializeField]
	private RectTransform[] _xValues; //Field offset: 0x50
	[SerializeField]
	private RectTransform[] _yValues; //Field offset: 0x58
	private Vector2 _limit; //Field offset: 0x60

	public DamageDistanceGraphView() { }

	[CompilerGenerated]
	internal static void <UpdateVisibility>g__update|13_0(RectTransform[] array, int count) { }

	private void DrawDot(Vector2 point, int index, bool addText, float yValue = 0, float xValue = 0) { }

	private void DrawGraph(IReadOnlyList<Vector2> points) { }

	private void DrawLine(Vector2 start, Vector2 end, int index) { }

	public void DrawLines(IReadOnlyList<Vector2> points, float xMax) { }

	private void DrawSeparators() { }

	private Vector2 GetPoint(float x, float y) { }

	private void UpdateVisibility(int count) { }

}

