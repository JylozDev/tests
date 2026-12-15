namespace Game.Battle.FaceAnimation;

public class FaceIdleAnimation
{
	internal class Expression
	{
		public string Name; //Field offset: 0x10
		[Min(0)]
		public float Chance; //Field offset: 0x18
		[Tooltip("Случайно зеркалить Left/Right шейпы.")]
		public bool CanMirror; //Field offset: 0x1C
		[Tooltip("Увести взгляд в точку Gaze на время эмоции (x зеркалится вместе с эмоцией или случайно).")]
		public bool OverrideGaze; //Field offset: 0x1D
		public Vector2 Gaze; //Field offset: 0x20
		[Range(0, 1)]
		[Tooltip("Насколько эмоция гасит базовое настроение (улыбка не должна смешиваться с недовольством).")]
		public float SuppressMood; //Field offset: 0x28
		public Vector2 AttackRange; //Field offset: 0x2C
		public Vector2 HoldRange; //Field offset: 0x34
		public Vector2 ReleaseRange; //Field offset: 0x3C
		public List<ShapeWeight> Shapes; //Field offset: 0x48
		public Int32[] Indexes; //Field offset: 0x50
		public Int32[] MirroredIndexes; //Field offset: 0x58
		public Single[] Delays; //Field offset: 0x60

		public Expression() { }

	}

	private enum GazeMode : int
	{
		Focus = 0,
		Scan = 1,
		Down = 2,
		Away = 3,
		Inspect = 4,
	}

	internal class NoiseChannel
	{
		public List<String> BlendShapes; //Field offset: 0x10
		[Range(0, 1)]
		public float Amplitude; //Field offset: 0x18
		[Min(0)]
		public float Frequency; //Field offset: 0x1C
		public Int32[] Indexes; //Field offset: 0x20

		public NoiseChannel() { }

	}

	internal struct ShapeWeight
	{
		public string BlendShapeName; //Field offset: 0x0
		[Range(0, 1)]
		public float Weight; //Field offset: 0x8

		public ShapeWeight(string blendShapeName, float weight) { }

	}

	[SerializeField]
	private bool _enabled; //Field offset: 0x10
	[Header("Mood")]
	[SerializeField]
	[Tooltip("Базовое выражение лица, которое держится постоянно.")]
	private List<ShapeWeight> _moodShapes; //Field offset: 0x18
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Насколько медленно «плавает» сила настроения.")]
	private float _moodVariation; //Field offset: 0x20
	[Min(0)]
	[SerializeField]
	private float _moodFrequency; //Field offset: 0x24
	[Header("Gaze")]
	[SerializeField]
	private bool _gazeEnabled; //Field offset: 0x28
	[Range(0, 2)]
	[SerializeField]
	[Tooltip("Множитель всех амплитуд взгляда.")]
	private float _gazeScale; //Field offset: 0x2C
	[Min(0)]
	[SerializeField]
	[Tooltip("Веса выбора следующего режима после фокуса.")]
	private float _gazeFocusChance; //Field offset: 0x30
	[Min(0)]
	[SerializeField]
	private float _gazeScanChance; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private float _gazeDownChance; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float _gazeAwayChance; //Field offset: 0x3C
	[Min(0)]
	[SerializeField]
	private float _gazeInspectChance; //Field offset: 0x40
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Разброс точки фокуса около центра.")]
	private float _gazeFocusRadius; //Field offset: 0x44
	[SerializeField]
	private Vector2 _gazeFocusHoldRange; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Сколько точек проходит взгляд, когда осматривается.")]
	private Vector2Int _gazeScanFixationsRange; //Field offset: 0x50
	[SerializeField]
	private Vector2 _gazeScanHoldRange; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Шаг взгляда по горизонтали между точками осмотра.")]
	private Vector2 _gazeScanStepRange; //Field offset: 0x60
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Шанс сменить направление осмотра на каждом шаге.")]
	private float _gazeScanReverseChance; //Field offset: 0x68
	[SerializeField]
	private Vector2 _gazeScanVerticalRange; //Field offset: 0x6C
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Насколько взгляд поднимается, когда уходит далеко в сторону.")]
	private float _gazeSideLift; //Field offset: 0x74
	[SerializeField]
	private Vector2 _gazeDownVerticalRange; //Field offset: 0x78
	[SerializeField]
	private Vector2 _gazeDownHoldRange; //Field offset: 0x80
	[SerializeField]
	private Vector2 _gazeAwayHorizontalRange; //Field offset: 0x88
	[SerializeField]
	private Vector2 _gazeAwayVerticalRange; //Field offset: 0x90
	[SerializeField]
	private Vector2 _gazeAwayHoldRange; //Field offset: 0x98
	[SerializeField]
	[Tooltip("Разглядывает точку в стороне: водит взглядом вокруг неё мелкими шагами.")]
	private Vector2 _gazeInspectHorizontalRange; //Field offset: 0xA0
	[SerializeField]
	private Vector2 _gazeInspectVerticalRange; //Field offset: 0xA8
	[Range(0, 0.5)]
	[SerializeField]
	private float _gazeInspectRadius; //Field offset: 0xB0
	[SerializeField]
	private Vector2Int _gazeInspectFixationsRange; //Field offset: 0xB4
	[SerializeField]
	private Vector2 _gazeInspectHoldRange; //Field offset: 0xBC
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Насколько раскрываются глаза, когда смотрит далеко в сторону.")]
	private float _gazeSideWiden; //Field offset: 0xC4
	[Range(0, 0.2)]
	[SerializeField]
	[Tooltip("Микросаккады — мелкие подёргивания взгляда во время фиксации.")]
	private float _gazeMicroRadius; //Field offset: 0xC8
	[SerializeField]
	private Vector2 _gazeMicroIntervalRange; //Field offset: 0xCC
	[SerializeField]
	[Tooltip("Длительность саккады: база + множитель * расстояние.")]
	private Vector2 _gazeSaccadeDuration; //Field offset: 0xD4
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Насколько веки опускаются, когда смотрит вниз.")]
	private float _gazeLidFollow; //Field offset: 0xDC
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Насколько поднимаются брови и веки, когда смотрит вверх.")]
	private float _gazeBrowFollow; //Field offset: 0xE0
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Сдвиг взгляда, начиная с которого может сработать моргание.")]
	private float _blinkOnGazeShiftThreshold; //Field offset: 0xE4
	[Range(0, 1)]
	[SerializeField]
	private float _blinkOnGazeShiftChance; //Field offset: 0xE8
	[Header("Expressions")]
	[SerializeField]
	private Vector2 _expressionPauseRange; //Field offset: 0xEC
	[SerializeField]
	private Vector2 _expressionIntensityRange; //Field offset: 0xF4
	[Min(0)]
	[SerializeField]
	[Tooltip("Разброс старта отдельных шейпов, сек — чтобы части лица двигались не синхронно.")]
	private float _expressionStagger; //Field offset: 0xFC
	[Range(0, 0.5)]
	[SerializeField]
	[Tooltip("Лёгкое «дыхание» силы эмоции во время удержания.")]
	private float _expressionWobble; //Field offset: 0x100
	[SerializeField]
	private List<Expression> _expressions; //Field offset: 0x108
	[Header("Noise")]
	[SerializeField]
	private List<NoiseChannel> _noiseChannels; //Field offset: 0x110
	private int _eyeLookInLeft; //Field offset: 0x118
	private int _eyeLookOutLeft; //Field offset: 0x11C
	private int _eyeLookUpLeft; //Field offset: 0x120
	private int _eyeLookDownLeft; //Field offset: 0x124
	private int _eyeLookInRight; //Field offset: 0x128
	private int _eyeLookOutRight; //Field offset: 0x12C
	private int _eyeLookUpRight; //Field offset: 0x130
	private int _eyeLookDownRight; //Field offset: 0x134
	private int _eyeBlinkLeft; //Field offset: 0x138
	private int _eyeBlinkRight; //Field offset: 0x13C
	private int _eyeWideLeft; //Field offset: 0x140
	private int _eyeWideRight; //Field offset: 0x144
	private int _browInnerUp; //Field offset: 0x148
	private Int32[] _moodIndexes; //Field offset: 0x150
	private bool _isStarted; //Field offset: 0x158
	private float _time; //Field offset: 0x15C
	private float _noiseSeed; //Field offset: 0x160
	private GazeMode _gazeMode; //Field offset: 0x164
	private int _gazeFixationsLeft; //Field offset: 0x168
	private float _gazeScanDirection; //Field offset: 0x16C
	private Vector2 _gazeInspectAnchor; //Field offset: 0x170
	private Vector2 _gazeFixation; //Field offset: 0x178
	private Vector2 _gazeFrom; //Field offset: 0x180
	private Vector2 _gazeTo; //Field offset: 0x188
	private Vector2 _gazeCurrent; //Field offset: 0x190
	private float _gazeHoldTime; //Field offset: 0x198
	private float _gazeMicroTime; //Field offset: 0x19C
	private float _gazeSaccadeTime; //Field offset: 0x1A0
	private float _gazeSaccadeLength; //Field offset: 0x1A4
	private bool _blinkRequested; //Field offset: 0x1A8
	private bool _isExpressionActive; //Field offset: 0x1A9
	private float _expressionTime; //Field offset: 0x1AC
	private float _expressionPause; //Field offset: 0x1B0
	private float _expressionAttack; //Field offset: 0x1B4
	private float _expressionHold; //Field offset: 0x1B8
	private float _expressionRelease; //Field offset: 0x1BC
	private float _expressionIntensity; //Field offset: 0x1C0
	private int _expression; //Field offset: 0x1C4
	private bool _isExpressionMirrored; //Field offset: 0x1C8

	public FaceIdleAnimation() { }

	private static void Add(Single[] weights, int index, float value) { }

	private static List<Expression> CreateDefaultExpressions() { }

	private static List<ShapeWeight> CreateDefaultMood() { }

	private static List<NoiseChannel> CreateDefaultNoiseChannels() { }

	public bool Evaluate(float deltaTime, Single[] weights) { }

	private float EvaluateExpression(float deltaTime, Single[] weights) { }

	private void EvaluateGaze(float deltaTime, Single[] weights) { }

	private void EvaluateMood(Single[] weights, float scale) { }

	private void EvaluateNoise(Single[] weights) { }

	private float ExpressionEnvelope(float time) { }

	private static int IndexOf(Dictionary<String, Int32> blendShapeNameToIndexes, string name) { }

	private void LookAt(Vector2 point) { }

	private static string Mirror(string name) { }

	private void NextGazeFixation() { }

	private Vector2 NextInspectPoint() { }

	private Vector2 NextScanPoint() { }

	private float Noise(float offset, float frequency) { }

	private int PickExpression() { }

	private Vector2 RandomFocusPoint() { }

	private static float RandomRange(Vector2 range) { }

	private static float RandomSign() { }

	public void Resolve(Dictionary<String, Int32> blendShapeNameToIndexes) { }

	private void SetFixation(GazeMode mode, Vector2 point, float hold) { }

	private static float SmootherStep(float t) { }

	private void Start() { }

	private void StartExpression() { }

}

