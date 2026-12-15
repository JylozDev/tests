namespace Utils.TweenAnimation;

public abstract class Vector2TweenAnimation : TweenAnimation
{
	[Header("Object")]
	[SerializeField]
	[Space]
	private Vector2 _from; //Field offset: 0x40
	[SerializeField]
	private Vector2 _to; //Field offset: 0x48

	protected Vector2TweenAnimation() { }

	protected virtual void SetAnimationProgress(float progress) { }

	protected abstract void SetValue(Vector2 value) { }

}

