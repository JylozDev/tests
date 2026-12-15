namespace IK;

public abstract class CartesianBlend2D
{
	private const int _itemSize = 3; //Field offset: 0x0
	private const float _eps = 0,0001; //Field offset: 0x0
	private Single[] _distancesBetweenPoints; //Field offset: 0x0
	private Single[] _weights; //Field offset: 0x0
	private Vector2[] _positions; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private Nullable<Single> _lastPx; //Field offset: 0x0
	private Nullable<Single> _lastPy; //Field offset: 0x0

	protected CartesianBlend2D`1() { }

	public T CalculateData(IReadOnlyList<T> values, float px, float py) { }

	protected abstract T Multiply(T data, float multiplier) { }

	public void RecalculateDistances(IReadOnlyList<Vector2> positions) { }

	private void RecalculateWeightsFor(float px, float py) { }

	protected abstract T Sum(T x, T y) { }

	private void TryRecalculateWeights(float px, float py) { }

}

