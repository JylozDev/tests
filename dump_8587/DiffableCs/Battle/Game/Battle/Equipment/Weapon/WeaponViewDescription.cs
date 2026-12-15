namespace Game.Battle.Equipment.Weapon;

public class WeaponViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<WeaponDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _muzzleFlashVFX; //Field offset: 0x18
	[SerializeField]
	private AssetReference _muzzleFlashVFXFPS; //Field offset: 0x20
	[SerializeField]
	private AssetReference _dropShellsVFX; //Field offset: 0x28
	[SerializeField]
	private AssetReference _shotSmokeVFX; //Field offset: 0x30
	[SerializeField]
	private AssetReference _muzzleSparkVFX; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <DropShellDelay>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <FocalLength>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private AimType <AimType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Switch <WwiseSwitch>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Switch <ItemType>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <Reload>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private WeaponAimViewDescription[] <AimMode>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <DisableCameraPhysicsForUseOptics>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private SightsType <OpticsSightsType>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private bool <IsBursting>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SexIKSet <MaleSet>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private SexIKSet <FemaleSet>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <WeaponShotClip>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <WeaponReloadClip>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <CinemachineShotClip>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private WeaponFireViewDescription <WeaponFire>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <IdleClip>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <TransitionToIdle>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <TransitionToIdleOnTakeTime>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <TransitionToIdleOnReloadTime>k__BackingField; //Field offset: 0x194
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MuzzleFromHandOffsetMan>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MuzzleFromHandOffsetWoman>k__BackingField; //Field offset: 0x1A4
	[CompilerGenerated]
	[SerializeField]
	private AnimatorOverrideController <OverrideFPSWeaponController>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[Header("Kill Logs")]
	[SerializeField]
	private KillLogIconSize <KillLogIconSize>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private Sprite <KillLogIcon>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private Dictionary<AimModeDescription, WeaponAimViewDescription> <WeaponAimViewDescription>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <MuzzleFlash>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <MuzzleFlashFPS>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <MuzzleSpark>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private LoadedComponentContent<ParticleSystem> <DropShell>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private LoadedComponentContent<ParticleSystem> <ShotSmoke>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x1F8

	public private WeaponAimViewDescription[] AimMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AimType AimType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnimationIKClip CinemachineShotClip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float DisableCameraPhysicsForUseOptics
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private LoadedComponentContent<ParticleSystem> DropShell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float DropShellDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private SexIKSet FemaleSet
	{
		[CompilerGenerated]
		 get { } //Length: 80
		[CompilerGenerated]
		private set { } //Length: 90
	}

	public private float FocalLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<WeaponDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKClip IdleClip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private bool IsBursting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Switch ItemType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Sprite KillLogIcon
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private KillLogIconSize KillLogIconSize
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private SexIKSet MaleSet
	{
		[CompilerGenerated]
		 get { } //Length: 80
		[CompilerGenerated]
		private set { } //Length: 87
	}

	public private PooledLoadedComponentContent<ParticleSystem> MuzzleFlash
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ParticleSystem> MuzzleFlashFPS
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector3 MuzzleFromHandOffsetMan
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Vector3 MuzzleFromHandOffsetWoman
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private PooledLoadedComponentContent<ParticleSystem> MuzzleSpark
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SightsType OpticsSightsType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnimatorOverrideController OverrideFPSWeaponController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event Reload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<ParticleSystem> ShotSmoke
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationIKClip TransitionToIdle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float TransitionToIdleOnReloadTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float TransitionToIdleOnTakeTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private Dictionary<AimModeDescription, WeaponAimViewDescription> WeaponAimViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponFireViewDescription WeaponFire
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationIKClip WeaponReloadClip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationIKClip WeaponShotClip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Switch WwiseSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public WeaponViewDescription() { }

	[CompilerGenerated]
	public WeaponAimViewDescription[] get_AimMode() { }

	[CompilerGenerated]
	public AimType get_AimType() { }

	[CompilerGenerated]
	public AnimationIKClip get_CinemachineShotClip() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public float get_DisableCameraPhysicsForUseOptics() { }

	[CompilerGenerated]
	public LoadedComponentContent<ParticleSystem> get_DropShell() { }

	[CompilerGenerated]
	public float get_DropShellDelay() { }

	[CompilerGenerated]
	public SexIKSet get_FemaleSet() { }

	[CompilerGenerated]
	public float get_FocalLength() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<WeaponDescription> get_Identified() { }

	[CompilerGenerated]
	public AnimationIKClip get_IdleClip() { }

	[CompilerGenerated]
	public bool get_IsBursting() { }

	[CompilerGenerated]
	public Switch get_ItemType() { }

	[CompilerGenerated]
	public Sprite get_KillLogIcon() { }

	[CompilerGenerated]
	public KillLogIconSize get_KillLogIconSize() { }

	[CompilerGenerated]
	public SexIKSet get_MaleSet() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_MuzzleFlash() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_MuzzleFlashFPS() { }

	[CompilerGenerated]
	public Vector3 get_MuzzleFromHandOffsetMan() { }

	[CompilerGenerated]
	public Vector3 get_MuzzleFromHandOffsetWoman() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_MuzzleSpark() { }

	[CompilerGenerated]
	public SightsType get_OpticsSightsType() { }

	[CompilerGenerated]
	public AnimatorOverrideController get_OverrideFPSWeaponController() { }

	[CompilerGenerated]
	public Event get_Reload() { }

	[CompilerGenerated]
	public LoadedComponentContent<ParticleSystem> get_ShotSmoke() { }

	[CompilerGenerated]
	public AnimationIKClip get_TransitionToIdle() { }

	[CompilerGenerated]
	public float get_TransitionToIdleOnReloadTime() { }

	[CompilerGenerated]
	public float get_TransitionToIdleOnTakeTime() { }

	[CompilerGenerated]
	public Dictionary<AimModeDescription, WeaponAimViewDescription> get_WeaponAimViewDescription() { }

	[CompilerGenerated]
	public WeaponFireViewDescription get_WeaponFire() { }

	[CompilerGenerated]
	public AnimationIKClip get_WeaponReloadClip() { }

	[CompilerGenerated]
	public AnimationIKClip get_WeaponShotClip() { }

	[CompilerGenerated]
	public Switch get_WwiseSwitch() { }

	[CompilerGenerated]
	private void set_AimMode(WeaponAimViewDescription[] value) { }

	[CompilerGenerated]
	private void set_AimType(AimType value) { }

	[CompilerGenerated]
	private void set_CinemachineShotClip(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_DisableCameraPhysicsForUseOptics(float value) { }

	[CompilerGenerated]
	private void set_DropShell(LoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_DropShellDelay(float value) { }

	[CompilerGenerated]
	private void set_FemaleSet(SexIKSet value) { }

	[CompilerGenerated]
	private void set_FocalLength(float value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<WeaponDescription> value) { }

	[CompilerGenerated]
	private void set_IdleClip(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_IsBursting(bool value) { }

	[CompilerGenerated]
	private void set_ItemType(Switch value) { }

	[CompilerGenerated]
	private void set_KillLogIcon(Sprite value) { }

	[CompilerGenerated]
	private void set_KillLogIconSize(KillLogIconSize value) { }

	[CompilerGenerated]
	private void set_MaleSet(SexIKSet value) { }

	[CompilerGenerated]
	private void set_MuzzleFlash(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_MuzzleFlashFPS(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_MuzzleFromHandOffsetMan(Vector3 value) { }

	[CompilerGenerated]
	private void set_MuzzleFromHandOffsetWoman(Vector3 value) { }

	[CompilerGenerated]
	private void set_MuzzleSpark(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_OpticsSightsType(SightsType value) { }

	[CompilerGenerated]
	private void set_OverrideFPSWeaponController(AnimatorOverrideController value) { }

	[CompilerGenerated]
	private void set_Reload(Event value) { }

	[CompilerGenerated]
	private void set_ShotSmoke(LoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_TransitionToIdle(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_TransitionToIdleOnReloadTime(float value) { }

	[CompilerGenerated]
	private void set_TransitionToIdleOnTakeTime(float value) { }

	[CompilerGenerated]
	private void set_WeaponAimViewDescription(Dictionary<AimModeDescription, WeaponAimViewDescription> value) { }

	[CompilerGenerated]
	private void set_WeaponFire(WeaponFireViewDescription value) { }

	[CompilerGenerated]
	private void set_WeaponReloadClip(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_WeaponShotClip(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_WwiseSwitch(Switch value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

