namespace Game.Battle.ContactType;

[DefaultMember("Item")]
public class SurfaceTypeViewDescriptions : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<SurfaceTypeViewDescription> _descriptions; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private long <SoundScratchDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private long <VfxScratchDuration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <DustVelocityThreshold>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private float _maxHitPlayerVfxDistance; //Field offset: 0x3C
	[SerializeField]
	private float _maxHitCharacterVfxDistance; //Field offset: 0x40
	[CompilerGenerated]
	private float <MaxHitPlayerVfxDistanceSqr>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private float <MaxHitCharacterVfxDistanceSqr>k__BackingField; //Field offset: 0x48
	private readonly Dictionary<Byte, SurfaceTypeViewDescription> _dictionary; //Field offset: 0x50
	private readonly List<PooledLoadedComponentContent`1<LocationHitParticleView>> _hitVfxes; //Field offset: 0x58
	private readonly List<PooledLoadedComponentContent`1<LocationHitParticleView>> _simplifiedHitVfxes; //Field offset: 0x60
	private readonly List<ILoadedContent> _burnoutVfxes; //Field offset: 0x68
	private readonly List<ILoadedContent> _dustVfxes; //Field offset: 0x70
	private readonly List<PooledLoadedComponentContent`1<SkidTrail>> _skidTrailVfxes; //Field offset: 0x78
	private readonly List<PooledLoadedComponentContent`1<ParticleSystem>> _vehicleContactVfxes; //Field offset: 0x80
	private readonly List<PooledLoadedComponentContent`1<ParticleSystem>> _helicopterBladesVfx; //Field offset: 0x88

	public IReadOnlyList<ILoadedContent> BurnoutVfxes
	{
		 get { } //Length: 5
	}

	public private float DustVelocityThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public IReadOnlyList<ILoadedContent> DustVfxes
	{
		 get { } //Length: 5
	}

	public IEnumerable<PooledLoadedComponentContent`1<ParticleSystem>> HelicopterBladesVfx
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<PooledLoadedComponentContent`1<LocationHitParticleView>> HitVfxes
	{
		 get { } //Length: 5
	}

	public SurfaceTypeViewDescription Item
	{
		 get { } //Length: 84
	}

	public private float MaxHitCharacterVfxDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxHitPlayerVfxDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public IReadOnlyList<PooledLoadedComponentContent`1<LocationHitParticleView>> SimplifiedHitVfxes
	{
		 get { } //Length: 5
	}

	public IReadOnlyList<PooledLoadedComponentContent`1<SkidTrail>> SkidTrailVfxes
	{
		 get { } //Length: 5
	}

	public private long SoundScratchDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public IEnumerable<PooledLoadedComponentContent`1<ParticleSystem>> VehicleContactVfxes
	{
		 get { } //Length: 8
	}

	public private long VfxScratchDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public SurfaceTypeViewDescriptions() { }

	public IReadOnlyList<ILoadedContent> get_BurnoutVfxes() { }

	[CompilerGenerated]
	public float get_DustVelocityThreshold() { }

	public IReadOnlyList<ILoadedContent> get_DustVfxes() { }

	public IEnumerable<PooledLoadedComponentContent`1<ParticleSystem>> get_HelicopterBladesVfx() { }

	public IReadOnlyList<PooledLoadedComponentContent`1<LocationHitParticleView>> get_HitVfxes() { }

	public SurfaceTypeViewDescription get_Item(byte surfaceType) { }

	[CompilerGenerated]
	public float get_MaxHitCharacterVfxDistanceSqr() { }

	[CompilerGenerated]
	public float get_MaxHitPlayerVfxDistanceSqr() { }

	public IReadOnlyList<PooledLoadedComponentContent`1<LocationHitParticleView>> get_SimplifiedHitVfxes() { }

	public IReadOnlyList<PooledLoadedComponentContent`1<SkidTrail>> get_SkidTrailVfxes() { }

	[CompilerGenerated]
	public long get_SoundScratchDuration() { }

	public IEnumerable<PooledLoadedComponentContent`1<ParticleSystem>> get_VehicleContactVfxes() { }

	[CompilerGenerated]
	public long get_VfxScratchDuration() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_DustVelocityThreshold(float value) { }

	[CompilerGenerated]
	private void set_MaxHitCharacterVfxDistanceSqr(float value) { }

	[CompilerGenerated]
	private void set_MaxHitPlayerVfxDistanceSqr(float value) { }

	[CompilerGenerated]
	private void set_SoundScratchDuration(long value) { }

	[CompilerGenerated]
	private void set_VfxScratchDuration(long value) { }

}

