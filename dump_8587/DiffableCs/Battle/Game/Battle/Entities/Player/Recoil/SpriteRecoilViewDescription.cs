namespace Game.Battle.Entities.Player.Recoil;

[CreateAssetMenu(fileName = "Recoil", menuName = "ScriptableObjects/SpriteRecoil")]
public class SpriteRecoilViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <BoundY>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <ThresholdY>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <CumulativeRandomScale>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <BulletRandomScale>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[Range(0, 0.2)]
	[SerializeField]
	private float <AttackDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Range(0, 2)]
	[SerializeField]
	private float <DecayStartDelay>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Range(1, 20)]
	[SerializeField]
	private float <DecayEasingSpeed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<Vector2> <Offsets>k__BackingField; //Field offset: 0x38

	public private float AttackDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float BoundY
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float BulletRandomScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CumulativeRandomScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float DecayEasingSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float DecayStartDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private List<Vector2> Offsets
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float ThresholdY
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SpriteRecoilViewDescription() { }

	[CompilerGenerated]
	public float get_AttackDuration() { }

	[CompilerGenerated]
	public float get_BoundY() { }

	[CompilerGenerated]
	public float get_BulletRandomScale() { }

	[CompilerGenerated]
	public float get_CumulativeRandomScale() { }

	[CompilerGenerated]
	public float get_DecayEasingSpeed() { }

	[CompilerGenerated]
	public float get_DecayStartDelay() { }

	[CompilerGenerated]
	public List<Vector2> get_Offsets() { }

	[CompilerGenerated]
	public float get_ThresholdY() { }

	[CompilerGenerated]
	private void set_AttackDuration(float value) { }

	[CompilerGenerated]
	private void set_BoundY(float value) { }

	[CompilerGenerated]
	private void set_BulletRandomScale(float value) { }

	[CompilerGenerated]
	private void set_CumulativeRandomScale(float value) { }

	[CompilerGenerated]
	private void set_DecayEasingSpeed(float value) { }

	[CompilerGenerated]
	private void set_DecayStartDelay(float value) { }

	[CompilerGenerated]
	private void set_Offsets(List<Vector2> value) { }

	[CompilerGenerated]
	private void set_ThresholdY(float value) { }

}

