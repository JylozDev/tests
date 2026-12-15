namespace Utils.TweenAnimation;

public class RealtimeLightIntensityTweenAnimation : FloatTweenAnimation
{
	[SerializeField]
	private RealtimeLight _realtimeLight; //Field offset: 0x48
	[SerializeField]
	private Light _light; //Field offset: 0x50

	public RealtimeLightIntensityTweenAnimation() { }

	protected virtual void SetValue(float value) { }

}

