namespace UnityEngine.Splines;

public interface ISpline : IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>
{

	public bool Closed
	{
		 get { } //Length: 0
	}

	public bool get_Closed() { }

	public BezierCurve GetCurve(int index) { }

	public float GetCurveInterpolation(int curveIndex, float curveDistance) { }

	public float GetCurveLength(int index) { }

	public float3 GetCurveUpVector(int index, float t) { }

	public float GetLength() { }

}

