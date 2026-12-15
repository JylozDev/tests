namespace UI;

[AddComponentMenu("UI/Procedural Frame", 12)]
[RequireComponent(typeof(CanvasRenderer))]
public class ProceduralFrame : MaskableGraphic
{
	[IsReadOnly]
	private struct GradientPoint
	{
		public readonly Vector2 Position; //Field offset: 0x0
		public readonly float Distance; //Field offset: 0x8
		public readonly Color Color; //Field offset: 0xC

		public GradientPoint(Vector2 position, float distance, Color color) { }

	}

	internal enum ProgressMode : int
	{
		Fill = 0,
		Trail = 1,
	}

	internal enum StartCorner : int
	{
		TopLeft = 0,
		TopRight = 1,
		BottomRight = 2,
		BottomLeft = 3,
	}

	private const float MinSegmentLength = 0,001; //Field offset: 0x0
	private const float MinMiterDenominator = 0,2; //Field offset: 0x0
	private const float MaxMiterScale = 4; //Field offset: 0x0
	private readonly List<Vector2> _points; //Field offset: 0xE0
	private readonly List<Vector2> _rangePoints; //Field offset: 0xE8
	private readonly List<GradientPoint> _gradientRangePoints; //Field offset: 0xF0
	[Range(0, 1)]
	[SerializeField]
	private float _progress; //Field offset: 0xF8
	[SerializeField]
	private ProgressMode _progressMode; //Field offset: 0xFC
	[SerializeField]
	private StartCorner _startCorner; //Field offset: 0x100
	[SerializeField]
	private bool _clockwise; //Field offset: 0x104
	[SerializeField]
	private bool _showTrack; //Field offset: 0x105
	[SerializeField]
	private bool _showTrackWhenEmpty; //Field offset: 0x106
	[Min(0)]
	[SerializeField]
	private float _thickness; //Field offset: 0x108
	[Min(0)]
	[SerializeField]
	private float _inset; //Field offset: 0x10C
	[Min(0)]
	[SerializeField]
	private float _cornerRadius; //Field offset: 0x110
	[Range(1, 12)]
	[SerializeField]
	private int _cornerSegments; //Field offset: 0x114
	[Range(0, 1)]
	[SerializeField]
	private float _trailLength; //Field offset: 0x118
	[Range(0, 1)]
	[SerializeField]
	private float _headLength; //Field offset: 0x11C
	[Range(0, 1)]
	[SerializeField]
	private float _headGradientStart; //Field offset: 0x120
	[Range(0, 1)]
	[SerializeField]
	private float _headGradientLength; //Field offset: 0x124
	[SerializeField]
	private Color _trackColor; //Field offset: 0x128
	[SerializeField]
	private Color _scanColor; //Field offset: 0x138
	[SerializeField]
	private Color _headColor; //Field offset: 0x148

	public float Progress
	{
		 get { } //Length: 9
		 set { } //Length: 110
	}

	public ProceduralFrame() { }

	private void AddCornerArc(List<Vector2> points, int corner, float left, float right, float bottom, float top, float radius, int cornerSegments) { }

	private static void AddGradientPoint(List<GradientPoint> points, Vector2 position, float distance, Color colorValue) { }

	private static void AddGradientPoint(List<GradientPoint> points, Vector2 segmentFrom, Vector2 segmentTo, float segmentStart, float segmentLength, float distance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor) { }

	private void AddGradientRange(VertexHelper vh, List<Vector2> points, float fromDistance, float toDistance, float gradientStartDistance, float gradientEndDistance) { }

	private void AddGradientRangePoints(List<Vector2> points, float fromDistance, float toDistance, List<GradientPoint> rangePoints, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor) { }

	private static void AddGradientSplitPoint(List<GradientPoint> points, Vector2 segmentFrom, Vector2 segmentTo, float segmentStart, float segmentLength, float rangeStart, float rangeEnd, float splitDistance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor) { }

	private void AddGradientStroke(VertexHelper vh, List<GradientPoint> points) { }

	private static void AddPoint(List<Vector2> points, Vector2 point) { }

	private void AddRange(VertexHelper vh, List<Vector2> points, float fromDistance, float toDistance, float totalLength, Color colorValue) { }

	private void AddRangePoints(List<Vector2> points, float fromDistance, float toDistance, List<Vector2> rangePoints) { }

	private void AddRoundedPoints(List<Vector2> points, float left, float right, float bottom, float top, float radius) { }

	private void AddSharpPoints(List<Vector2> points, float left, float right, float bottom, float top) { }

	private void AddStroke(VertexHelper vh, List<Vector2> points, Color colorValue, bool closed) { }

	private static void AddVertex(VertexHelper vh, Vector2 position, Color colorValue) { }

	private static Color EvaluateGradientColor(float distance, float gradientStartDistance, float gradientEndDistance, Color scanColor, Color headColor) { }

	public float get_Progress() { }

	private static void GetClockwiseCornerAngles(int corner, out float startAngle, out float endAngle) { }

	private static Vector2 GetClockwiseCornerEntry(int corner, float left, float right, float bottom, float top, float radius) { }

	private static Vector2 GetClockwiseCornerExit(int corner, float left, float right, float bottom, float top, float radius) { }

	private static Vector2 GetCornerCenter(int corner, float left, float right, float bottom, float top, float radius) { }

	private Vector2 GetCornerEntry(int corner, float left, float right, float bottom, float top, float radius) { }

	private Vector2 GetCornerExit(int corner, float left, float right, float bottom, float top, float radius) { }

	private static Vector2 GetGradientStrokeOffset(List<GradientPoint> points, int index) { }

	private static Vector2 GetNormal(Vector2 direction) { }

	private List<Vector2> GetPoints(float left, float right, float bottom, float top) { }

	private static Vector2 GetSharpPoint(int corner, float left, float right, float bottom, float top) { }

	private static Vector2 GetStrokeOffset(List<Vector2> points, int index, bool closed) { }

	private static float GetTotalLength(List<Vector2> points) { }

	private static bool IsClosedPath(List<Vector2> points) { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_Progress(float value) { }

	public void SetProgress(float progress) { }

	private static int WrapCorner(int corner) { }

}

