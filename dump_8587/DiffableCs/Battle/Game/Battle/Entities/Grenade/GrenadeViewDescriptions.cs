namespace Game.Battle.Entities.Grenade;

public class GrenadeViewDescriptions : ViewDescriptions<GrenadeDescription, GrenadeViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Через какое время после начала броска показываем индикацию")]
	private float <DelayToShowIndicator>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <BlindEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Header("Grenade camera shaking")]
	[SerializeField]
	[Tooltip("Длительность тряски камеры при взрыве гранаты рядом с игроком")]
	private long <ShakingDuration>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("График затухания амплитуды для тряски камеры")]
	private AnimationCurve <ShakingAmplitudeEvaluator>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Частота тряски камеры при взрыве гранаты")]
	private float <MaxFrequencyGain>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Range(0, 1000)]
	[SerializeField]
	[Tooltip("Задержка появления гранаты на случай, если нам не удалось найти персонажа, бросившего гранату")]
	private long <OtherOwnersGrenadeSpawnTimeDelay>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	[Tooltip("Граната может появиться далеко от персонажа, её бросившего. Дистанция указывает предел, насколько далеко мы можем отодвинуть гранату от её реальной позиции в сторону руки персонажа")]
	private float <SmoothingOfGrenadeSpawnPositionMaxDistance>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Range(0, 5)]
	[SerializeField]
	[Tooltip("Граната может появиться далеко от персонажа, её бросившего. За указанное время граната вернётся в действительную позицию.")]
	private float <SmoothingOfGrenadeSpawnPositionDuration>k__BackingField; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("Расстояние на котором тряска камеры будет работать")]
	private float _grenadeExplosionDistance; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private NoiseSettings <NoiseSettings>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <AngularSpeedRandomRange>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private float <SmokeExtraTime>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private float <MinIconAlpha>k__BackingField; //Field offset: 0x7C
	[Header("Asset references")]
	[SerializeField]
	private AssetReference _collisionWithSurfaceVfx; //Field offset: 0x80
	[SerializeField]
	private AssetReference _trajectoryVfx; //Field offset: 0x88
	[SerializeField]
	private AssetReference _trajectoryHitPreviewVfx; //Field offset: 0x90
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <CollisionWithSurfaceVfx>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private PooledLoadedComponentContent<GrenadePathView> <TrajectoryVfx>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <TrajectoryGrenadePathVfx>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private float <GrenadeExplosionDistanceSqr>k__BackingField; //Field offset: 0xB0

	public private Vector2 AngularSpeedRandomRange
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Event BlindEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> CollisionWithSurfaceVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float DelayToShowIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float GrenadeExplosionDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float MaxFrequencyGain
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MinIconAlpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private NoiseSettings NoiseSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long OtherOwnersGrenadeSpawnTimeDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private AnimationCurve ShakingAmplitudeEvaluator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long ShakingDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private float SmokeExtraTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SmoothingOfGrenadeSpawnPositionDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SmoothingOfGrenadeSpawnPositionMaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private PooledLoadedComponentContent<Transform> TrajectoryGrenadePathVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<GrenadePathView> TrajectoryVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GrenadeViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public Vector2 get_AngularSpeedRandomRange() { }

	[CompilerGenerated]
	public Event get_BlindEvent() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_CollisionWithSurfaceVfx() { }

	[CompilerGenerated]
	public float get_DelayToShowIndicator() { }

	[CompilerGenerated]
	public float get_GrenadeExplosionDistanceSqr() { }

	[CompilerGenerated]
	public float get_MaxFrequencyGain() { }

	[CompilerGenerated]
	public float get_MinIconAlpha() { }

	[CompilerGenerated]
	public NoiseSettings get_NoiseSettings() { }

	[CompilerGenerated]
	public long get_OtherOwnersGrenadeSpawnTimeDelay() { }

	[CompilerGenerated]
	public AnimationCurve get_ShakingAmplitudeEvaluator() { }

	[CompilerGenerated]
	public long get_ShakingDuration() { }

	[CompilerGenerated]
	public float get_SmokeExtraTime() { }

	[CompilerGenerated]
	public float get_SmoothingOfGrenadeSpawnPositionDuration() { }

	[CompilerGenerated]
	public float get_SmoothingOfGrenadeSpawnPositionMaxDistance() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_TrajectoryGrenadePathVfx() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GrenadePathView> get_TrajectoryVfx() { }

	[CompilerGenerated]
	private void set_AngularSpeedRandomRange(Vector2 value) { }

	[CompilerGenerated]
	private void set_BlindEvent(Event value) { }

	[CompilerGenerated]
	private void set_CollisionWithSurfaceVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_DelayToShowIndicator(float value) { }

	[CompilerGenerated]
	private void set_GrenadeExplosionDistanceSqr(float value) { }

	[CompilerGenerated]
	private void set_MaxFrequencyGain(float value) { }

	[CompilerGenerated]
	private void set_MinIconAlpha(float value) { }

	[CompilerGenerated]
	private void set_NoiseSettings(NoiseSettings value) { }

	[CompilerGenerated]
	private void set_OtherOwnersGrenadeSpawnTimeDelay(long value) { }

	[CompilerGenerated]
	private void set_ShakingAmplitudeEvaluator(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_ShakingDuration(long value) { }

	[CompilerGenerated]
	private void set_SmokeExtraTime(float value) { }

	[CompilerGenerated]
	private void set_SmoothingOfGrenadeSpawnPositionDuration(float value) { }

	[CompilerGenerated]
	private void set_SmoothingOfGrenadeSpawnPositionMaxDistance(float value) { }

	[CompilerGenerated]
	private void set_TrajectoryGrenadePathVfx(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_TrajectoryVfx(PooledLoadedComponentContent<GrenadePathView> value) { }

}

