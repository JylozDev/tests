namespace Core;

[Extension]
public static class Extensions
{
	private class RollbackLayerAssignment : IDisposable
	{
		private readonly List<GameObject> _gameObjects; //Field offset: 0x10
		private readonly int _layer; //Field offset: 0x18
		private bool _isDisposed; //Field offset: 0x1C

		public RollbackLayerAssignment(List<GameObject> gameObjects, int layer) { }

		public override void Dispose() { }

	}

	private static Vector3[] _corners; //Field offset: 0x0

	private static Extensions() { }

	public static long Clamp(long value, long min, long max) { }

	[Extension]
	public static TSource First(List<TSource> source, Func<TSource, Boolean> predicate) { }

	[Extension]
	public static TSource First(TSource[] source, Func<TSource, Boolean> predicate) { }

	[CanBeNull]
	[Extension]
	public static TSource FirstOrDefault(List<TSource> source, Func<TSource, Boolean> predicate) { }

	[CanBeNull]
	[Extension]
	public static TSource FirstOrDefault(TSource[] source, Func<TSource, Boolean> predicate) { }

	private static void GatherTransformsWithLayer(List<GameObject> gameObjects, GameObject root, int layer) { }

	[Extension]
	public static long Get(INow now) { }

	[Extension]
	public static string GetFullName(GameObject gameObject) { }

	[Extension]
	public static Bounds GetWorldBounds(Bounds localBounds, Transform transform) { }

	[Extension]
	public static Vector2 GetWorldPosition(RectTransform transform) { }

	[Extension]
	public static Vector2 GetWorldPositionIgnorePivot(RectTransform transform, Vector2 position) { }

	[Extension]
	public static Vector2 GetWorldPositionYInverse(RectTransform transform) { }

	[Extension]
	public static Rect GetWorldRect(RectTransform transform) { }

	[Extension]
	public static Vector2 GetWorldSize(RectTransform transform) { }

	[Extension]
	public static T Random(ReadOnlyEnum<T> enum) { }

	[Extension]
	public static void SetActive(GameObject[] objects, bool isActive) { }

	[Extension]
	public static void SetActive(Component monoBehaviour, bool isActive) { }

	[Extension]
	public static void SetActive(Component[] components, bool isActive) { }

	[Extension]
	public static void SetActive(GameObject go, bool isActive) { }

	[Extension]
	public static void SetEnabled(Behaviour behaviour, bool isEnabled) { }

	[Extension]
	public static void SetLayerRecursively(GameObject go, int layer, string tag = null, int excludingLayer = -1) { }

	[Extension]
	public static void SetPivotWithWorldPositionStays(RectTransform transform, Vector2 pivot) { }

	[Extension]
	public static void SetWorldPositionIgnorePivot(RectTransform transform, Vector2 position) { }

	[Extension]
	public static IDisposable SwitchLayerToLayerRecursively(GameObject go, int layerFrom, int layerTo) { }

	[Extension]
	public static Vector2 Vector2(Vector3 vector3) { }

	[Extension]
	public static Vector3 Vector3(Vector2 vector2) { }

	[Extension]
	public static Vector2 WorldToNormalizedUnclamped(RectTransform transform, Vector2 worldPos) { }

}

