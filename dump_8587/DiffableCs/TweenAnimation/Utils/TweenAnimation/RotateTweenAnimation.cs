namespace Utils.TweenAnimation;

public class RotateTweenAnimation : TransformTweenAnimation
{
	[SerializeField]
	private bool _inLocal; //Field offset: 0x60

	public RotateTweenAnimation() { }

	protected virtual void SetValue(Vector3 value) { }

}

