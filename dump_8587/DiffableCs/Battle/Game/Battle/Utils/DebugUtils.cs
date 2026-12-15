namespace Game.Battle.Utils;

public static class DebugUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Color color; //Field offset: 0x10
		public float length; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x24
		public float radius; //Field offset: 0x30

		public <>c__DisplayClass17_0() { }

		internal void <DrawCapsule>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public GameObject cube; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal void <DrawObb>b__0() { }

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ts", "counter", null})]
	private class DurationComparer : Comparer<ValueTuple`3<Int64, Int64, Action>>
	{

		public DurationComparer() { }

		public virtual int Compare(ValueTuple<Int64, Int64, Action> x, ValueTuple<Int64, Int64, Action> y) { }

	}

	private const float _height = 0,01; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"ts", "counter", "action"})]
	private static readonly SortedSet<ValueTuple`3<Int64, Int64, Action>> _gizmos; //Field offset: 0x0
	private static INow _now; //Field offset: 0x8
	private static long _counter; //Field offset: 0x10

	private static DebugUtils() { }

	public static void DrawBox(in Vector3 position, in Quaternion orientation, float width, float height, float length, Color color) { }

	public static void DrawCapsule(Vector3 position, float length, float radius, Color color, long duration) { }

	public static void DrawGrid(float length, float step, Color color, float duration) { }

	public static void DrawLine(float x1, float y1, float x2, float y2, Color color, float duration) { }

	public static void DrawLine(float x1, float y1, float z1, float x2, float y2, float z2, Color color, float duration) { }

	public static void DrawLine(Vector3 from, Vector3 to, Color color, float duration) { }

	public static void DrawObb(OBB obb, IRegisterDisposable registerDisposable) { }

	public static void DrawObbs(IReadOnlyList<OBB> obbs, IRegisterDisposable registerDisposable) { }

	public static void DrawPoint(in Vector3 position, in Color color, float scale = 1, float duration = 0, bool depthTest = true) { }

	public static void DrawRect(float x, float y, Vector2 rect, Color color, float duration, bool isCenterPoint = true) { }

	public static void DrawRect(float x1, float y1, float x2, float y2, Color color, float duration) { }

	public static void DrawRect3D(float x1, float y1, float z1, float x2, float y2, float z2, Color color, float duration) { }

	public static void DrawRect3D(Vector3 position, Vector3 size, Color color, float duration) { }

	public static void DrawWireSphere(in Vector3 position, in Color color, float radius = 1, float duration = 0, bool depthTest = true) { }

	public static void Init(GizmosContainer gizmosContainer, INow now) { }

	private static void OnDrawGizmos() { }

	public static Vector3 ToUnityVector3(Vector3 vector) { }

}

