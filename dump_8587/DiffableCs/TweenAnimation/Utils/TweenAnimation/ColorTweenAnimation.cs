namespace Utils.TweenAnimation;

public class ColorTweenAnimation : TweenAnimation
{
	[Header("Object")]
	[SerializeField]
	[Space]
	private Graphic _graphic; //Field offset: 0x40
	[SerializeField]
	private Color _from; //Field offset: 0x48
	[SerializeField]
	private Color _to; //Field offset: 0x58

	public ColorTweenAnimation() { }

	protected virtual void SetAnimationProgress(float progress) { }

	private void SetValue(Color color) { }

}

