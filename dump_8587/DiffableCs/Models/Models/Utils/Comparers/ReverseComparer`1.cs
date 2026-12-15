namespace Models.Utils.Comparers;

public class ReverseComparer : IComparer<T>
{
	private readonly IComparer<T> _comparer; //Field offset: 0x0

	public ReverseComparer`1(IComparer<T> comparer) { }

	public override int Compare(T x, T y) { }

}

