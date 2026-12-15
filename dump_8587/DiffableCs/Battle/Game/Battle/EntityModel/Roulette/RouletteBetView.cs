namespace Game.Battle.EntityModel.Roulette;

public class RouletteBetView : MonoBehaviour
{
	private static readonly int _playAnimation; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<RouletteBetDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Hover>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Animator <WinAnimation>k__BackingField; //Field offset: 0x38

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<RouletteBetDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject Hover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Vector3 Position
	{
		 get { } //Length: 71
	}

	private Animator WinAnimation
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static RouletteBetView() { }

	public RouletteBetView() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public IdentifiedProperty<RouletteBetDescription> get_Description() { }

	[CompilerGenerated]
	public GameObject get_Hover() { }

	public Vector3 get_Position() { }

	[CompilerGenerated]
	private Animator get_WinAnimation() { }

	public void PlayWinAnimation() { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_Description(IdentifiedProperty<RouletteBetDescription> value) { }

	[CompilerGenerated]
	private void set_Hover(GameObject value) { }

	[CompilerGenerated]
	private void set_WinAnimation(Animator value) { }

}

