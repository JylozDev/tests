namespace UnityEngine.Splines;

public struct BezierCurve : IEquatable<BezierCurve>
{
	public float3 P0; //Field offset: 0x0
	public float3 P1; //Field offset: 0xC
	public float3 P2; //Field offset: 0x18
	public float3 P3; //Field offset: 0x24

	public float3 Tangent0
	{
		 get { } //Length: 63
		 set { } //Length: 60
	}

	public float3 Tangent1
	{
		 get { } //Length: 64
		 set { } //Length: 61
	}

	public BezierCurve(float3 p0, float3 p1) { }

	public BezierCurve(float3 p0, float3 p1, float3 p2) { }

	public BezierCurve(float3 p0, float3 p1, float3 p2, float3 p3) { }

	public BezierCurve(BezierKnot a, BezierKnot b) { }

	public override bool Equals(BezierCurve other) { }

	public virtual bool Equals(object obj) { }

	public static BezierCurve FromTangent(float3 pointA, float3 tangentOutA, float3 pointB, float3 tangentInB) { }

	public float3 get_Tangent0() { }

	public float3 get_Tangent1() { }

	public virtual int GetHashCode() { }

	public BezierCurve GetInvertedCurve() { }

	public static bool op_Equality(BezierCurve left, BezierCurve right) { }

	public static bool op_Inequality(BezierCurve left, BezierCurve right) { }

	public void set_Tangent0(float3 value) { }

	public void set_Tangent1(float3 value) { }

	public BezierCurve Transform(float4x4 matrix) { }

}

