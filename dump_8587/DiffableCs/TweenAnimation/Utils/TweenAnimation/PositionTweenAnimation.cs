namespace Utils.TweenAnimation;

public class PositionTweenAnimation : TransformTweenAnimation
{
	[SerializeField]
	private bool _inLocal; //Field offset: 0x60

	public PositionTweenAnimation() { }

	protected virtual void SetValue(Vector3 value) { }

}

