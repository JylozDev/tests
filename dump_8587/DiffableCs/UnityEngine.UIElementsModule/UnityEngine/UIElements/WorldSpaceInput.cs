namespace UnityEngine.UIElements;

internal static class WorldSpaceInput
{
	internal struct PickResult
	{
		public static readonly PickResult Empty; //Field offset: 0x0
		public Collider collider; //Field offset: 0x0
		public UIDocument document; //Field offset: 0x8
		public VisualElement pickedElement; //Field offset: 0x10
		public float distance; //Field offset: 0x18
		public Vector3 normal; //Field offset: 0x1C
		public Vector3 point; //Field offset: 0x28
		public Vector3 localPoint; //Field offset: 0x34

		private static PickResult() { }

		internal void ComputeCollisionData(Ray ray) { }

	}


	internal static Bounds GetPicking3DLocalBounds(VisualElement ve) { }

	internal static Bounds GetPicking3DWorldBounds(VisualElement ve) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Assembly-CSharp-testable"})]
	internal static VisualElement PerformPick(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	private static VisualElement PerformPick2D(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	private static VisualElement PerformPick2D_LocalPoint(VisualElement root, Vector3 localPoint, List<VisualElement> picked = null) { }

	private static VisualElement PerformPick3D(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	internal static VisualElement Pick_Internal(UIDocument document, Ray documentRay, List<VisualElement> outResults = null) { }

	public static VisualElement Pick3D(UIDocument document, Ray worldRay, out float distance) { }

	public static VisualElement Pick3D(IPanel panel, Ray panelRay, List<VisualElement> outResults = null) { }

	public static VisualElement Pick3D(VisualElement rootVisualElement, Ray localRay, List<VisualElement> outResults = null) { }

	public static PickResult PickDocument3D(Ray worldRay, float maxDistance = ∞, int layerMask = -5) { }

}

