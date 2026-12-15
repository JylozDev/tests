namespace Game.Battle.EntityModel.Roulette;

public class RouletteWheelView : MonoBehaviour
{
	private readonly int _trigger; //Field offset: 0x20
	private readonly int _randomIndex; //Field offset: 0x24
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <BallNormalizedShift>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <BallContainerForShift>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private Animator _wheelAnimator; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private int <AnimationsCount>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private List<Int32> _wheelNumbers; //Field offset: 0x48
	public Action<String> SoundEventPosted; //Field offset: 0x50
	private float _fromShift; //Field offset: 0x58
	private float _toShift; //Field offset: 0x5C
	private float _lastShift; //Field offset: 0x60

	public private int AnimationsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private Transform BallContainerForShift
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float BallNormalizedShift
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public RouletteWheelView() { }

	[CompilerGenerated]
	public int get_AnimationsCount() { }

	[CompilerGenerated]
	private Transform get_BallContainerForShift() { }

	[CompilerGenerated]
	public float get_BallNormalizedShift() { }

	public void RollWheel(int winningNumber, int animationIndex) { }

	[CompilerGenerated]
	private void set_AnimationsCount(int value) { }

	[CompilerGenerated]
	private void set_BallContainerForShift(Transform value) { }

	[CompilerGenerated]
	private void set_BallNormalizedShift(float value) { }

	private void Update() { }

}

