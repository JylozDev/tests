namespace UnityEngine.LowLevelPhysics2D;

public struct PhysicsAABB
{
	[SerializeField]
	private Vector2 m_LowerBound; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_UpperBound; //Field offset: 0x8

	public bool isValid
	{
		[IsReadOnly]
		 get { } //Length: 55
	}

	public Vector2 lowerBound
	{
		[IsReadOnly]
		 get { } //Length: 18
		 set { } //Length: 4
	}

	public Vector2 upperBound
	{
		[IsReadOnly]
		 get { } //Length: 19
		 set { } //Length: 5
	}

	[IsReadOnly]
	public bool get_isValid() { }

	[IsReadOnly]
	public Vector2 get_lowerBound() { }

	[IsReadOnly]
	public Vector2 get_upperBound() { }

	public void set_lowerBound(Vector2 value) { }

	public void set_upperBound(Vector2 value) { }

	[IsReadOnly]
	public virtual string ToString() { }

}

