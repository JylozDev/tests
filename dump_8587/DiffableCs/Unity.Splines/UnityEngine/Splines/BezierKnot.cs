namespace UnityEngine.Splines;

public struct BezierKnot : ISerializationCallbackReceiver, IEquatable<BezierKnot>
{
	public float3 Position; //Field offset: 0x0
	public float3 TangentIn; //Field offset: 0xC
	public float3 TangentOut; //Field offset: 0x18
	public quaternion Rotation; //Field offset: 0x24

	public BezierKnot(float3 position) { }

	public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut) { }

	public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut, quaternion rotation) { }

	internal BezierKnot BakeTangentDirectionToRotation(bool mirrored, BezierTangent main = 1) { }

	public override bool Equals(BezierKnot other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public static BezierKnot op_Addition(BezierKnot knot, float3 rhs) { }

	public static BezierKnot op_Subtraction(BezierKnot knot, float3 rhs) { }

	public virtual string ToString() { }

	public BezierKnot Transform(float4x4 matrix) { }

}

