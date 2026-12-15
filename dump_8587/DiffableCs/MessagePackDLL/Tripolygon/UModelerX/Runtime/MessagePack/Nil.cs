namespace Tripolygon.UModelerX.Runtime.MessagePack;

public struct Nil : IEquatable<Nil>
{
	public static readonly Nil Default; //Field offset: 0x0

	private static Nil() { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Nil other) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

