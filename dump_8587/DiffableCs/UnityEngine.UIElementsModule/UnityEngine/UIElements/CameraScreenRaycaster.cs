namespace UnityEngine.UIElements;

internal class CameraScreenRaycaster : IScreenRaycaster
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Camera> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Update>b__3_0(Camera a, Camera b) { }

	}

	internal class CameraRayEnumerator : IEnumerator<ValueTuple`3<Ray, Camera, Boolean>>, IEnumerator, IDisposable, IEnumerable<ValueTuple`3<Ray, Camera, Boolean>>, IEnumerable
	{
		private Camera[] m_Cameras; //Field offset: 0x10
		private int m_LayerMask; //Field offset: 0x18
		private Vector2 m_MousePosition; //Field offset: 0x1C
		private Nullable<Int32> m_TargetDisplay; //Field offset: 0x24
		private int m_Index; //Field offset: 0x2C
		private Camera m_CurrentCamera; //Field offset: 0x30
		private Ray m_CurrentRay; //Field offset: 0x38
		private bool m_IsInsideCameraRect; //Field offset: 0x50

		public override ValueTuple<Ray, Camera, Boolean> Current
		{
			 get { } //Length: 128
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 208
		}

		public CameraRayEnumerator() { }

		public override void Dispose() { }

		public override ValueTuple<Ray, Camera, Boolean> get_Current() { }

		public override IEnumerator<ValueTuple`3<Ray, Camera, Boolean>> GetEnumerator() { }

		public static CameraRayEnumerator GetPooled(Camera[] cameras, int layerMask, Vector2 mousePosition, Nullable<Int32> targetDisplay) { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	public Camera[] cameras; //Field offset: 0x10
	public Camera[] singleCamera; //Field offset: 0x18
	public int layerMask; //Field offset: 0x20

	public CameraScreenRaycaster() { }

	private static bool IsValid(Camera camera, int layerMask, Nullable<Int32> targetDisplay) { }

	public override IEnumerable<ValueTuple`3<Ray, Camera, Boolean>> MakeRay(Vector2 mousePosition, int pointerId, Nullable<Int32> targetDisplay) { }

	private static bool MakeRay(Camera camera, Vector2 mousePosition, out Ray ray) { }

	public override void Update() { }

}

