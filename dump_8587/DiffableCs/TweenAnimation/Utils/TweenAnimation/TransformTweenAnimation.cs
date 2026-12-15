namespace Utils.TweenAnimation;

public abstract class TransformTweenAnimation : Vector3TweenAnimation
{
	private Transform _transform; //Field offset: 0x58

	public Transform Transform
	{
		 get { } //Length: 121
	}

	protected TransformTweenAnimation() { }

	public Transform get_Transform() { }

}

