namespace Game.Battle.ContactType;

public class SurfaceTypeViewDescription : ISerializationCallbackReceiver
{
	private const int FullHitVfxPoolSize = 4; //Field offset: 0x0
	private const int SimplifiedHitVfxPoolSize = 8; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private SurfaceTypeValue <SurfaceType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Header("Sounds")]
	[SerializeField]
	private Switch <SoundSwitch>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <MeleeHit>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <WeaponHit>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleCollisionLowVelocitySound>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleCollisionHighVelocitySound>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleScratchSound>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Settings")]
	[SerializeField]
	private bool <NeedContactVfx>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private bool <CanCarSkiddingThisSurface>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	[SerializeField]
	private bool <CanCarDustingThisSurface>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <CarSuspensionShakingBySpeed>k__BackingField; //Field offset: 0x58
	[Header("VFXs")]
	[SerializeField]
	private AssetReference _hitAsset; //Field offset: 0x60
	[SerializeField]
	private AssetReference _simplifiedHitAsset; //Field offset: 0x68
	[SerializeField]
	private AssetReference _burnoutAsset; //Field offset: 0x70
	[SerializeField]
	private AssetReference _dustAsset; //Field offset: 0x78
	[SerializeField]
	private AssetReference _skidTrailAsset; //Field offset: 0x80
	[SerializeField]
	private AssetReference _vehicleLowVelocityContactVfx; //Field offset: 0x88
	[SerializeField]
	private AssetReference _vehicleHighVelocityContactVfx; //Field offset: 0x90
	[SerializeField]
	private AssetReference _vehicleScratchVfx; //Field offset: 0x98
	[SerializeField]
	private AssetReference _helicopterBladesVfx; //Field offset: 0xA0
	public PooledLoadedComponentContent<BurnoutSmokeVfx> BurnoutVfxContent; //Field offset: 0xA8
	public PooledLoadedComponentContent<BurnoutSmokeVfx> DustVfxContent; //Field offset: 0xB0
	[CompilerGenerated]
	private PooledLoadedComponentContent<LocationHitParticleView> <HitVfx>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SkidTrail> <SkidTrailVfx>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <VehicleLowVelocityContactVfx>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <VehicleHighVelocityContactVfx>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <VehicleScratchVfx>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <HelicopterBladesVfx>k__BackingField; //Field offset: 0xE0
	private PooledLoadedComponentContent<LocationHitParticleView> _simplifiedHitVfx; //Field offset: 0xE8

	public private bool CanCarDustingThisSurface
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool CanCarSkiddingThisSurface
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnimationCurve CarSuspensionShakingBySpeed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> HelicopterBladesVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<LocationHitParticleView> HitVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event MeleeHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool NeedContactVfx
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PooledLoadedComponentContent<SkidTrail> SkidTrailVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch SoundSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SurfaceTypeValue SurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event VehicleCollisionHighVelocitySound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event VehicleCollisionLowVelocitySound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> VehicleHighVelocityContactVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ParticleSystem> VehicleLowVelocityContactVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event VehicleScratchSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> VehicleScratchVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event WeaponHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SurfaceTypeViewDescription() { }

	[CompilerGenerated]
	public bool get_CanCarDustingThisSurface() { }

	[CompilerGenerated]
	public bool get_CanCarSkiddingThisSurface() { }

	[CompilerGenerated]
	public AnimationCurve get_CarSuspensionShakingBySpeed() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_HelicopterBladesVfx() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LocationHitParticleView> get_HitVfx() { }

	[CompilerGenerated]
	public Event get_MeleeHit() { }

	[CompilerGenerated]
	public bool get_NeedContactVfx() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SkidTrail> get_SkidTrailVfx() { }

	[CompilerGenerated]
	public Switch get_SoundSwitch() { }

	[CompilerGenerated]
	public SurfaceTypeValue get_SurfaceType() { }

	[CompilerGenerated]
	public Event get_VehicleCollisionHighVelocitySound() { }

	[CompilerGenerated]
	public Event get_VehicleCollisionLowVelocitySound() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_VehicleHighVelocityContactVfx() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_VehicleLowVelocityContactVfx() { }

	[CompilerGenerated]
	public Event get_VehicleScratchSound() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_VehicleScratchVfx() { }

	[CompilerGenerated]
	public Event get_WeaponHit() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CanCarDustingThisSurface(bool value) { }

	[CompilerGenerated]
	private void set_CanCarSkiddingThisSurface(bool value) { }

	[CompilerGenerated]
	private void set_CarSuspensionShakingBySpeed(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_HelicopterBladesVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_HitVfx(PooledLoadedComponentContent<LocationHitParticleView> value) { }

	[CompilerGenerated]
	private void set_MeleeHit(Event value) { }

	[CompilerGenerated]
	private void set_NeedContactVfx(bool value) { }

	[CompilerGenerated]
	private void set_SkidTrailVfx(PooledLoadedComponentContent<SkidTrail> value) { }

	[CompilerGenerated]
	private void set_SoundSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_SurfaceType(SurfaceTypeValue value) { }

	[CompilerGenerated]
	private void set_VehicleCollisionHighVelocitySound(Event value) { }

	[CompilerGenerated]
	private void set_VehicleCollisionLowVelocitySound(Event value) { }

	[CompilerGenerated]
	private void set_VehicleHighVelocityContactVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_VehicleLowVelocityContactVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_VehicleScratchSound(Event value) { }

	[CompilerGenerated]
	private void set_VehicleScratchVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_WeaponHit(Event value) { }

	public bool TryGetSimplifiedHitVfx(out PooledLoadedComponentContent<LocationHitParticleView>& result) { }

}

