namespace IK;

public abstract class Blend1D
{
	private Single[] _positions; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	protected Blend1D`1() { }

	public T CalculateData(IReadOnlyList<T> values, float px) { }

	protected abstract T Multiply(T data, float multiplier) { }

	public void SetPositions(IReadOnlyList<Single> positions) { }

	protected abstract T Sum(T x, T y) { }

}

