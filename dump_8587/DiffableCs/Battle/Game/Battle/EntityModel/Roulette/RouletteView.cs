namespace Game.Battle.EntityModel.Roulette;

public class RouletteView : MonoBehaviour
{
	internal enum Phase : int
	{
		None = 0,
		Opening = 1,
		BetsPhase = 2,
		RollingPhase = 3,
		DollyPhase = 4,
		RewardPhase = 5,
	}

	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<RouletteBetView> <Bets>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<GameObject> <Fields>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RouletteWheelView <WheelView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Phase> <PhaseState>k__BackingField; //Field offset: 0x48
	private readonly Dictionary<String, RouletteBetView> _betViewsByIds; //Field offset: 0x50
	private readonly Dictionary<Collider, RouletteBetView> _betViewsByColliders; //Field offset: 0x58
	private bool _initialized; //Field offset: 0x60
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x64

	public private List<RouletteBetView> Bets
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<GameObject> Fields
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<Phase> PhaseState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private RouletteWheelView WheelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RouletteView() { }

	[CompilerGenerated]
	public List<RouletteBetView> get_Bets() { }

	[CompilerGenerated]
	public List<GameObject> get_Fields() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public EnumStateElement<Phase> get_PhaseState() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public RouletteWheelView get_WheelView() { }

	public Vector3 GetBetPosition(RouletteBetDescription description) { }

	public void PostEvent(string eventKey) { }

	[CompilerGenerated]
	private void set_Bets(List<RouletteBetView> value) { }

	[CompilerGenerated]
	private void set_Fields(List<GameObject> value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_PhaseState(EnumStateElement<Phase> value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_WheelView(RouletteWheelView value) { }

	public bool TryGetBetView(RouletteBetDescription description, out RouletteBetView view) { }

	public bool TryGetBetView(Collider collider, out RouletteBetView view) { }

	private void TryInitialize() { }

}

