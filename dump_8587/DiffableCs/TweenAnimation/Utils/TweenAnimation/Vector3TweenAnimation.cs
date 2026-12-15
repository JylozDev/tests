namespace Utils.TweenAnimation;

public abstract class Vector3TweenAnimation : TweenAnimation
{
	[Header("Object")]
	[SerializeField]
	[Space]
	private Vector3 _from; //Field offset: 0x40
	[SerializeField]
	private Vector3 _to; //Field offset: 0x4C

	protected Vector3TweenAnimation() { }

	protected virtual void SetAnimationProgress(float progress) { }

	protected abstract void SetValue(Vector3 value) { }

}

