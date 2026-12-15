namespace IK;

public interface ITransformSource
{

	public List<ValueTuple`2<Int32, Transform>> AnimatedTransformsOrder
	{
		 get { } //Length: 0
	}

	public Transform Target
	{
		 get { } //Length: 0
	}

	public List<ValueTuple`2<Int32, Transform>> get_AnimatedTransformsOrder() { }

	public Transform get_Target() { }

	public bool TryGetTransformByHash(int hash, out Transform transform) { }

}

