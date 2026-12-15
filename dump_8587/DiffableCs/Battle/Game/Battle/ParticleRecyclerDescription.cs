namespace Game.Battle;

[CreateAssetMenu(fileName = "ParticleRecyclerDescription", menuName = "ScriptableObjects/ViewDescription/ParticleRecyclerDescription", order = 99)]
public class ParticleRecyclerDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private int <Amount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <MinProbability>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <MaxProbability>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <MinProbabilityPlayer>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <MaxProbabilityPlayer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Player hit vfx simplification")]
	[Min(0)]
	[SerializeField]
	[Tooltip("Попадания игрока считаются кучными, если новое попадание ближе этого расстояния к предыдущему. В кучной серии эффекты чередуются: полный, упрощённый, полный...")]
	private float <PlayerHitClusterDistance>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	[Tooltip("Максимальная пауза между попаданиями игрока, при которой серия ещё считается непрерывной, сек.")]
	private float <PlayerHitClusterDuration>k__BackingField; //Field offset: 0x30

	public private int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float MaxProbability
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxProbabilityPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinProbability
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinProbabilityPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float PlayerHitClusterDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float PlayerHitClusterDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public ParticleRecyclerDescription() { }

	[CompilerGenerated]
	public int get_Amount() { }

	[CompilerGenerated]
	public float get_MaxProbability() { }

	[CompilerGenerated]
	public float get_MaxProbabilityPlayer() { }

	[CompilerGenerated]
	public float get_MinProbability() { }

	[CompilerGenerated]
	public float get_MinProbabilityPlayer() { }

	[CompilerGenerated]
	public float get_PlayerHitClusterDistance() { }

	[CompilerGenerated]
	public float get_PlayerHitClusterDuration() { }

	[CompilerGenerated]
	private void set_Amount(int value) { }

	[CompilerGenerated]
	private void set_MaxProbability(float value) { }

	[CompilerGenerated]
	private void set_MaxProbabilityPlayer(float value) { }

	[CompilerGenerated]
	private void set_MinProbability(float value) { }

	[CompilerGenerated]
	private void set_MinProbabilityPlayer(float value) { }

	[CompilerGenerated]
	private void set_PlayerHitClusterDistance(float value) { }

	[CompilerGenerated]
	private void set_PlayerHitClusterDuration(float value) { }

}

