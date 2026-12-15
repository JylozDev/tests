namespace UnityEngine.Splines;

public interface IHasEmptyCurves
{

	public IReadOnlyList<Int32> EmptyCurves
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> get_EmptyCurves() { }

}

