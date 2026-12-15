namespace Tripolygon.UModelerX.Runtime;

public struct PlaneEx
{
	public static PlaneEx DefaultPlane; //Field offset: 0x0
	[SerializeField]
	private Vector3 normal; //Field offset: 0x0
	[SerializeField]
	private float distance; //Field offset: 0xC
	private Matrix4x4Ex axisMatrix; //Field offset: 0x10
	private Vector3 forward; //Field offset: 0x90
	private Vector3 right; //Field offset: 0x9C
	[CompilerGenerated]
	private bool <IsValid>k__BackingField; //Field offset: 0xA8

	public float Distance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Vector3 Forward
	{
		 get { } //Length: 25
	}

	public private bool IsValid
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Vector3 Normal
	{
		 get { } //Length: 18
		 set { } //Length: 164
	}

	public Vector3 Right
	{
		 get { } //Length: 25
	}

	private static PlaneEx() { }

	public PlaneEx(Vector3 a, Vector3 b, Vector3 c) { }

	public PlaneEx(Vector3 inNormal, Vector3 inPoint) { }

	public PlaneEx(Vector3 inNormal, float d) { }

	private void CalcAxisMatrix() { }

	public float CalcDistanceToPoint(Vector3 pt) { }

	public void CheckValid() { }

	public Vector3 ClosestOnPlane(Vector3 pos) { }

	public virtual bool Equals(object obj) { }

	public Vector3 FromPlaneCoord(Vector2 pos) { }

	public float get_Distance() { }

	public Vector3 get_Forward() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsValid() { }

	public Vector3 get_Normal() { }

	public Vector3 get_Right() { }

	private Matrix4x4Ex GetAxisMatrix() { }

	public virtual int GetHashCode() { }

	public bool IsEquivalent(PlaneEx plane) { }

	public bool IsReverseEquivalent(PlaneEx plane) { }

	public static bool op_Equality(PlaneEx a, PlaneEx b) { }

	public static bool op_Inequality(PlaneEx a, PlaneEx b) { }

	public bool Rayhit(Vector3 origin, Vector3 direction, out float t, bool excludeBackface = false) { }

	public bool Rayhit(Ray ray, out float t) { }

	public void set_Distance(float value) { }

	[CompilerGenerated]
	private void set_IsValid(bool value) { }

	public void set_Normal(Vector3 value) { }

	public void SetPlaneEx(Vector3 inNormal, Vector3 inPoint) { }

	public Vector2 ToPlaneCoord(Vector3 pos) { }

	public Vector3 ToPlaneCoord3D(Vector3 pos) { }

	public virtual string ToString() { }

}

