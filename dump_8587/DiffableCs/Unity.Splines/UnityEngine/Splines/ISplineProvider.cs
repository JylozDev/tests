namespace UnityEngine.Splines;

[Obsolete("Use ISplineContainer instead.")]
public interface ISplineProvider
{

	public IEnumerable<Spline> Splines
	{
		 get { } //Length: 0
	}

	public IEnumerable<Spline> get_Splines() { }

}

