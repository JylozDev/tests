namespace Utils.TweenAnimation;

public class RealtimeLightColorTweenAnimation : TweenAnimation
{
	[SerializeField]
	private Light _light; //Field offset: 0x40
	[SerializeField]
	private Gradient _gradient; //Field offset: 0x48

	public RealtimeLightColorTweenAnimation() { }

	protected virtual void SetAnimationProgress(float progress) { }

	private void SetValue(Color color) { }

}

