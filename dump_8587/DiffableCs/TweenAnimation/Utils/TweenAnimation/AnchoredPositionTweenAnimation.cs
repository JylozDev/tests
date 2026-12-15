namespace Utils.TweenAnimation;

public class AnchoredPositionTweenAnimation : TweenAnimation
{
	[Header("Object")]
	[SerializeField]
	[Space]
	private Vector2 _from; //Field offset: 0x40
	[SerializeField]
	private Vector2 _to; //Field offset: 0x48
	private RectTransform _transform; //Field offset: 0x50

	public RectTransform Transform
	{
		 get { } //Length: 207
	}

	public AnchoredPositionTweenAnimation() { }

	public RectTransform get_Transform() { }

	protected virtual void SetAnimationProgress(float progress) { }

	private void SetValue(Vector2 value) { }

}

