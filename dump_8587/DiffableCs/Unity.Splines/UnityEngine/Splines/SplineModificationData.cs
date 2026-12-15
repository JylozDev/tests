namespace UnityEngine.Splines;

internal struct SplineModificationData
{
	public readonly Spline Spline; //Field offset: 0x0
	public readonly SplineModification Modification; //Field offset: 0x8
	public readonly int KnotIndex; //Field offset: 0xC
	public readonly float PrevCurveLength; //Field offset: 0x10
	public readonly float NextCurveLength; //Field offset: 0x14

	public SplineModificationData(Spline spline, SplineModification modification, int knotIndex, float prevCurveLength, float nextCurveLength) { }

}

