namespace UI;

public abstract class BaseHealthBarView : MonoBehaviour
{
	private enum State : int
	{
		None = 0,
		Increasing = 1,
		Decreasing = 2,
	}

	private const float _epsilon = 0,0001; //Field offset: 0x0
	[SerializeField]
	private float _speed; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <BlinkTween>k__BackingField; //Field offset: 0x28
	private State _state; //Field offset: 0x30
	private float _target; //Field offset: 0x34
	protected float _current; //Field offset: 0x38

	public private TweenAnimation BlinkTween
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected BaseHealthBarView() { }

	protected abstract void ApplyColor(bool isIncrease) { }

	[CompilerGenerated]
	public TweenAnimation get_BlinkTween() { }

	private void OnEnable() { }

	protected void ReapplyValue() { }

	[CompilerGenerated]
	private void set_BlinkTween(TweenAnimation value) { }

	public void SetAmount(float amount) { }

	public void SetAmountInstantly(float amount) { }

	private void SetDecreaseState() { }

	private void SetIncreaseState() { }

	protected abstract void SetValue(float current, float target) { }

	private void Update() { }

}

