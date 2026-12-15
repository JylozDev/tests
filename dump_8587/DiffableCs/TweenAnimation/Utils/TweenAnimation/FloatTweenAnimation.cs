namespace Utils.TweenAnimation;

public abstract class FloatTweenAnimation : TweenAnimation
{
	[Header("Object")]
	[SerializeField]
	[Space]
	private float _from; //Field offset: 0x40
	[SerializeField]
	private float _to; //Field offset: 0x44

	protected FloatTweenAnimation() { }

	protected virtual void SetAnimationProgress(float progress) { }

	protected abstract void SetValue(float value) { }

}

