namespace Utils.UiState;

public class StateTweenAnimationInfo : StateInfo<TweenAnimation>
{
	internal enum TweenAction : int
	{
		None = 0,
		Play = 1,
		PlayReversed = 2,
		Stop = 3,
		SetProgress = 4,
	}

	[SerializeField]
	private TweenAction _action; //Field offset: 0x18
	[Range(0, 1)]
	[SerializeField]
	private float _progress; //Field offset: 0x1C

	public TweenAction Action
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float Progress
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public StateTweenAnimationInfo() { }

	public virtual void Apply(TweenAnimation target) { }

	public TweenAction get_Action() { }

	public float get_Progress() { }

	public void set_Action(TweenAction value) { }

	public void set_Progress(float value) { }

	public virtual void Take(TweenAnimation target) { }

}

