namespace UnityEngine.Splines;

public abstract class SplineComponent : MonoBehaviour
{
	internal enum AlignAxis : int
	{
		XAxis = 0,
		YAxis = 1,
		ZAxis = 2,
		NegativeXAxis = 3,
		NegativeYAxis = 4,
		NegativeZAxis = 5,
	}

	private readonly float3[] m_AlignAxisToVector; //Field offset: 0x20

	protected SplineComponent() { }

	protected float3 GetAxis(AlignAxis axis) { }

}

