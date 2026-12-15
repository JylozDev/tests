namespace Game.Battle.Entities.Grenade;

public class GrenadeViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Header("Settings")]
	[SerializeField]
	private IdentifiedProperty<GrenadeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Event <ImpactEvent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <CollisionWithSurfaceEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <HasSmokescreen>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <TerminateSmokescreenVfxOnDispose>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[SerializeField]
	private Color <SmokescreenColor>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private float <SmokeExtraRange>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <SmokeLevelByTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Indicator")]
	[SerializeField]
	[Tooltip("Показываем ли индикацию гранат вообще")]
	private bool <IndicatorEnabled>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Иконка индикации гранат")]
	private Sprite <IndicatorIcon>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Дистанция, ближе которой отрисовываем индикацию")]
	private float <IndicatorVisibleDistance>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Дистанция, дальше которой иконка (которая в круге) будет в состоянии \"Далеко\"")]
	private float <IndicatorIsFarDistance>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Размер иконки (которая в поле зрения) при максимальной дистации")]
	private float <IndicatorMinScale>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Смещение индикации относительно центра гранаты")]
	private Vector3 <IndicatorPosOffset>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[Header("Kill Logs")]
	[SerializeField]
	private KillLogIconSize <KillLogIconSize>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Sprite <KillLogIcon>k__BackingField; //Field offset: 0x78
	[Header("Assets")]
	[SerializeField]
	private AssetReference _grenade; //Field offset: 0x80
	[SerializeField]
	private AssetReference _grenadeImpact; //Field offset: 0x88
	[SerializeField]
	[Tooltip("Только если установлен HasSmokeScreen")]
	private AssetReference _smokescreenVfx; //Field offset: 0x90
	[CompilerGenerated]
	private PooledLoadedComponentContent<GrenadeView> <Grenade>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <GrenadeImpactVfx>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<AerosolGrenadeVfxView> <SmokescreenVfx>k__BackingField; //Field offset: 0xA8

	public private Event CollisionWithSurfaceEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<GrenadeView> Grenade
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ParticleSystem> GrenadeImpactVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private bool HasSmokescreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<GrenadeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ImpactEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IndicatorEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Sprite IndicatorIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float IndicatorIsFarDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float IndicatorMinScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 IndicatorPosOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private float IndicatorVisibleDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Sprite KillLogIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private KillLogIconSize KillLogIconSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float SmokeExtraRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private AnimationCurve SmokeLevelByTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Color SmokescreenColor
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private PooledLoadedComponentContent<AerosolGrenadeVfxView> SmokescreenVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private bool TerminateSmokescreenVfxOnDispose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public GrenadeViewDescription() { }

	[CompilerGenerated]
	public Event get_CollisionWithSurfaceEvent() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GrenadeView> get_Grenade() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_GrenadeImpactVfx() { }

	[CompilerGenerated]
	public bool get_HasSmokescreen() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<GrenadeDescription> get_Identified() { }

	[CompilerGenerated]
	public Event get_ImpactEvent() { }

	[CompilerGenerated]
	public bool get_IndicatorEnabled() { }

	[CompilerGenerated]
	public Sprite get_IndicatorIcon() { }

	[CompilerGenerated]
	public float get_IndicatorIsFarDistance() { }

	[CompilerGenerated]
	public float get_IndicatorMinScale() { }

	[CompilerGenerated]
	public Vector3 get_IndicatorPosOffset() { }

	[CompilerGenerated]
	public float get_IndicatorVisibleDistance() { }

	[CompilerGenerated]
	public Sprite get_KillLogIcon() { }

	[CompilerGenerated]
	public KillLogIconSize get_KillLogIconSize() { }

	[CompilerGenerated]
	public float get_SmokeExtraRange() { }

	[CompilerGenerated]
	public AnimationCurve get_SmokeLevelByTime() { }

	[CompilerGenerated]
	public Color get_SmokescreenColor() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<AerosolGrenadeVfxView> get_SmokescreenVfx() { }

	[CompilerGenerated]
	public bool get_TerminateSmokescreenVfxOnDispose() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CollisionWithSurfaceEvent(Event value) { }

	[CompilerGenerated]
	private void set_Grenade(PooledLoadedComponentContent<GrenadeView> value) { }

	[CompilerGenerated]
	private void set_GrenadeImpactVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_HasSmokescreen(bool value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<GrenadeDescription> value) { }

	[CompilerGenerated]
	private void set_ImpactEvent(Event value) { }

	[CompilerGenerated]
	private void set_IndicatorEnabled(bool value) { }

	[CompilerGenerated]
	private void set_IndicatorIcon(Sprite value) { }

	[CompilerGenerated]
	private void set_IndicatorIsFarDistance(float value) { }

	[CompilerGenerated]
	private void set_IndicatorMinScale(float value) { }

	[CompilerGenerated]
	private void set_IndicatorPosOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_IndicatorVisibleDistance(float value) { }

	[CompilerGenerated]
	private void set_KillLogIcon(Sprite value) { }

	[CompilerGenerated]
	private void set_KillLogIconSize(KillLogIconSize value) { }

	[CompilerGenerated]
	private void set_SmokeExtraRange(float value) { }

	[CompilerGenerated]
	private void set_SmokeLevelByTime(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_SmokescreenColor(Color value) { }

	[CompilerGenerated]
	private void set_SmokescreenVfx(PooledLoadedComponentContent<AerosolGrenadeVfxView> value) { }

	[CompilerGenerated]
	private void set_TerminateSmokescreenVfxOnDispose(bool value) { }

}

