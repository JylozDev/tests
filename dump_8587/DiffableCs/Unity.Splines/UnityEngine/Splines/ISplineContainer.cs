namespace UnityEngine.Splines;

public interface ISplineContainer
{

	public KnotLinkCollection KnotLinkCollection
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Spline> Splines
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public KnotLinkCollection get_KnotLinkCollection() { }

	public IReadOnlyList<Spline> get_Splines() { }

	public void set_Splines(IReadOnlyList<Spline> value) { }

}

