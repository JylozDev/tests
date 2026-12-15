namespace Utils.TweenAnimation;

public class LensFlareIntensityTweenAnimation : FloatTweenAnimation
{
	[SerializeField]
	private LensFlareCullingView lensFlareCullingView; //Field offset: 0x48
	[SerializeField]
	private LensFlareComponentSRP _lensFlareComponent; //Field offset: 0x50

	public LensFlareIntensityTweenAnimation() { }

	protected virtual void SetValue(float value) { }

}

