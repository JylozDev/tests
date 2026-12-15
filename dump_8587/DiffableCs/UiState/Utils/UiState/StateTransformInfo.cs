namespace Utils.UiState;

public class StateTransformInfo : StateInfo<Transform>
{
	[SerializeField]
	private Vector3 _localPosition; //Field offset: 0x18
	[SerializeField]
	private Vector3 _localVector3Rotation; //Field offset: 0x24
	[SerializeField]
	private Vector3 _localScale; //Field offset: 0x30

	public Vector3 LocalEulerAngles
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 LocalPosition
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 LocalScale
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public StateTransformInfo() { }

	public virtual void Apply(Transform target) { }

	public Vector3 get_LocalEulerAngles() { }

	public Vector3 get_LocalPosition() { }

	public Vector3 get_LocalScale() { }

	public void set_LocalEulerAngles(Vector3 value) { }

	public void set_LocalPosition(Vector3 value) { }

	public void set_LocalScale(Vector3 value) { }

	public virtual void Take(Transform target) { }

}

