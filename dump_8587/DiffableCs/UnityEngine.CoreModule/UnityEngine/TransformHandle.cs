namespace UnityEngine;

[NativeClass("TransformHandle")]
[UsedByNativeCode]
public struct TransformHandle : IEquatable<TransformHandle>, IComparable<TransformHandle>
{
	internal IntPtr pTransformData; //Field offset: 0x0
	[SerializeField]
	internal EntityId id; //Field offset: 0x8

	public override int CompareTo(TransformHandle other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(TransformHandle other) { }

	public virtual int GetHashCode() { }

}

