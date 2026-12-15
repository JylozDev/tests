namespace UnityEngine.Splines;

public struct SplineKnotIndex : IEquatable<SplineKnotIndex>
{
	public static SplineKnotIndex Invalid; //Field offset: 0x0
	public int Spline; //Field offset: 0x0
	public int Knot; //Field offset: 0x4

	private static SplineKnotIndex() { }

	public SplineKnotIndex(int spline, int knot) { }

	public override bool Equals(SplineKnotIndex otherIndex) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public bool IsValid() { }

	public static bool op_Equality(SplineKnotIndex indexA, SplineKnotIndex indexB) { }

	public static bool op_Inequality(SplineKnotIndex indexA, SplineKnotIndex indexB) { }

	public virtual string ToString() { }

}

