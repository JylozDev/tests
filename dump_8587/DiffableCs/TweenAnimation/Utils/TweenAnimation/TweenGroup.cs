namespace Utils.TweenAnimation;

public class TweenGroup : MonoBehaviour
{
	[SerializeField]
	private TweenAnimation[] _tweens; //Field offset: 0x20

	public TweenGroup() { }

	public void EndAnimation() { }

	public bool IsPlaying() { }

	public void Play() { }

	public void PlayReversed() { }

	public void ResetAnimation() { }

	public void SetAnimationProgress(float progress) { }

	public void Stop() { }

}

