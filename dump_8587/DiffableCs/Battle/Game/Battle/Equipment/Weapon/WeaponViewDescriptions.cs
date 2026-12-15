namespace Game.Battle.Equipment.Weapon;

public class WeaponViewDescriptions : ViewDescriptions<WeaponDescription, WeaponViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private RTPC <BulletsLeftInMagazine>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Switch <MeleeSwitch>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <NoWeaponInHandDistance>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <MaxRaycastDistance>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <NoAimingWithWeaponDistance>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <HidePlayerWithSqrMagnitude>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private RuntimeAnimatorController <DefaultFPSWeaponController>k__BackingField; //Field offset: 0x48
	[SerializeField]
	[Space]
	private AssetReference _preloadedMuzzleFlashVFX; //Field offset: 0x50
	[SerializeField]
	private AssetReference _preloadedFirstPersonMuzzleFlashVFX; //Field offset: 0x58
	[SerializeField]
	private AssetReference _preloadedDropShellsVFX; //Field offset: 0x60
	[SerializeField]
	private AssetReference _preloadedShotSmokeVFX; //Field offset: 0x68
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <PreloadedMuzzleFlash>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <PreloadedFirstPersonMuzzleFlash>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private LoadedComponentContent<ParticleSystem> <PreloadedDropShell>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private LoadedComponentContent<ParticleSystem> <PreloadedShotSmoke>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private float <AmmoBarShowTime>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private float <AmmoBarHideTime>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private float <AmmoBarShowAfterReloadDelay>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Range(0, 100)]
	[SerializeField]
	private int <AmmoBarLowValuePercentThreshold>k__BackingField; //Field offset: 0x9C

	public private float AmmoBarHideTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private int AmmoBarLowValuePercentThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private float AmmoBarShowAfterReloadDelay
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float AmmoBarShowTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 591
	}

	public private RTPC BulletsLeftInMagazine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RuntimeAnimatorController DefaultFPSWeaponController
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float HidePlayerWithSqrMagnitude
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxRaycastDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Switch MeleeSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float NoAimingWithWeaponDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float NoWeaponInHandDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private LoadedComponentContent<ParticleSystem> PreloadedDropShell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private PooledLoadedComponentContent<ParticleSystem> PreloadedFirstPersonMuzzleFlash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> PreloadedMuzzleFlash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<ParticleSystem> PreloadedShotSmoke
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public WeaponViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public float get_AmmoBarHideTime() { }

	[CompilerGenerated]
	public int get_AmmoBarLowValuePercentThreshold() { }

	[CompilerGenerated]
	public float get_AmmoBarShowAfterReloadDelay() { }

	[CompilerGenerated]
	public float get_AmmoBarShowTime() { }

	[CompilerGenerated]
	public RTPC get_BulletsLeftInMagazine() { }

	[CompilerGenerated]
	public RuntimeAnimatorController get_DefaultFPSWeaponController() { }

	[CompilerGenerated]
	public float get_HidePlayerWithSqrMagnitude() { }

	[CompilerGenerated]
	public float get_MaxRaycastDistance() { }

	[CompilerGenerated]
	public Switch get_MeleeSwitch() { }

	[CompilerGenerated]
	public float get_NoAimingWithWeaponDistance() { }

	[CompilerGenerated]
	public float get_NoWeaponInHandDistance() { }

	[CompilerGenerated]
	public LoadedComponentContent<ParticleSystem> get_PreloadedDropShell() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_PreloadedFirstPersonMuzzleFlash() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_PreloadedMuzzleFlash() { }

	[CompilerGenerated]
	public LoadedComponentContent<ParticleSystem> get_PreloadedShotSmoke() { }

	[CompilerGenerated]
	private void set_AmmoBarHideTime(float value) { }

	[CompilerGenerated]
	private void set_AmmoBarLowValuePercentThreshold(int value) { }

	[CompilerGenerated]
	private void set_AmmoBarShowAfterReloadDelay(float value) { }

	[CompilerGenerated]
	private void set_AmmoBarShowTime(float value) { }

	[CompilerGenerated]
	private void set_BulletsLeftInMagazine(RTPC value) { }

	[CompilerGenerated]
	private void set_DefaultFPSWeaponController(RuntimeAnimatorController value) { }

	[CompilerGenerated]
	private void set_HidePlayerWithSqrMagnitude(float value) { }

	[CompilerGenerated]
	private void set_MaxRaycastDistance(float value) { }

	[CompilerGenerated]
	private void set_MeleeSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_NoAimingWithWeaponDistance(float value) { }

	[CompilerGenerated]
	private void set_NoWeaponInHandDistance(float value) { }

	[CompilerGenerated]
	private void set_PreloadedDropShell(LoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_PreloadedFirstPersonMuzzleFlash(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_PreloadedMuzzleFlash(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_PreloadedShotSmoke(LoadedComponentContent<ParticleSystem> value) { }

}

