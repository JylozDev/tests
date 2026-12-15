namespace Models.Models.BreakableColliderHits;

public class BreakableColliderHitsModel
{
	private const float _extraQuantizeSpaceForBounds = 1; //Field offset: 0x0
	private readonly DictionaryData<Int32, BreakableColliderHitData> _data; //Field offset: 0x0
	private readonly Dictionary<T, Int32> _breakableColliderToIndex; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Width", "Height", "Length"})]
	private readonly Func<T, ValueTuple`3<Single, Single, Single>> _getQuantizeBoundsFunc; //Field offset: 0x0

	public BreakableColliderHitsModel`1(DictionaryData<Int32, BreakableColliderHitData> data, Dictionary<T, Int32> breakableColliderToIndex, Func<T, ValueTuple`3<Single, Single, Single>> getQuantizeBoundsFunc) { }

	public void AddHit(T description, in Vector3 localPosition, in Vector3 localDirection, BreakableColliderHitTypeDescription type) { }

	public void Clear() { }

	public bool Contains(T description) { }

	public bool TryGet(T description, out Vector3 localPosition, out Vector3 localDirection, out BreakableColliderHitTypeDescription type) { }

}

