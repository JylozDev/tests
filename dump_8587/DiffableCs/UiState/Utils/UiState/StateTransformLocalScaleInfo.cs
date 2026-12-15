namespace Utils.UiState;

public class StateTransformLocalScaleInfo : StateInfo<Transform>
{
	[SerializeField]
	private Vector2 _localScale; //Field offset: 0x18

	public StateTransformLocalScaleInfo() { }

	public virtual void Apply(Transform target) { }

	public virtual void Take(Transform target) { }

}

