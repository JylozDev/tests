namespace Game.Battle;

public class BattleScreenView : MonoBehaviour
{
	[SerializeField]
	private PhysicsSceneDebugRendererComponent _physicsSceneDebugRenderer; //Field offset: 0x20
	[SerializeField]
	private PlayerSkeletonDebugRendererComponent _playerSkeletonDebugRenderer; //Field offset: 0x28
	[SerializeField]
	private PlayerHitBoxDebugRendererComponent _playerHitBoxDebugRenderer; //Field offset: 0x30
	[SerializeField]
	private GizmosContainer _gizmosContainer; //Field offset: 0x38
	[SerializeField]
	private DebugShotsView _debugShotsView; //Field offset: 0x40
	[SerializeField]
	private PhysicsDebugView _physicsDebugView; //Field offset: 0x48
	[SerializeField]
	private CarSettingsCheatView _carSettingsCheatView; //Field offset: 0x50
	[SerializeField]
	private HelicopterSettingsCheatView _helicopterSettingsCheatView; //Field offset: 0x58
	[SerializeField]
	private DebugEntityIdView _debugEntityIdView; //Field offset: 0x60
	[SerializeField]
	private DebugReplicationDataBytesView debugReplicationDataBytesView; //Field offset: 0x68
	[SerializeField]
	private DebugReplicationPacketsBytesView debugReplicationPacketsBytesView; //Field offset: 0x70
	[SerializeField]
	private BattleAssistanceDebugView _battleAssistanceDebugView; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ParticleSpawner <ParticleSpawner>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ParticleSpawnerLate <ParticleSpawnerLate>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private BulletTrailVfxSpawner <BulletTrailVfxSpawner>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Camera <Camera>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private UniversalAdditionalCameraData <UniversalAdditionalCameraData>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private CinemachineBrain <CameraBrain>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKView <CameraAnimation>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Volume <Volume>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private GameObject <UiEventObject>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private GameObject <AmbienceGameObject>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <ArmedCharacterCamera>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private CarCameraView <CarCamera>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <HelicopterCamera>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <EmotionCamera>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <SprintCamera>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <HideCamera>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <CloseToGroundCamera>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <KnockoutCamera>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <WaterCamera>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private MixingCamera <BattleMixingCamera>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private SkidTrailSpawner <SkidTrailSpawner>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private ExhaustSmokeVfxSpawner <ExhaustSmokeVfxSpawner>k__BackingField; //Field offset: 0x128
	private CinemachineAimingCameraFollow _armedAimingCameraFollow; //Field offset: 0x130

	public private GameObject AmbienceGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CinemachineAimingCameraFollow ArmedAimingCameraFollow
	{
		 get { } //Length: 167
	}

	public private CinemachineVirtualCamera ArmedCharacterCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BattleAssistanceDebugView BattleAssistanceDebugView
	{
		 get { } //Length: 5
	}

	public private MixingCamera BattleMixingCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BulletTrailVfxSpawner BulletTrailVfxSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Camera Camera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationIKView CameraAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CinemachineBrain CameraBrain
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarCameraView CarCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CarSettingsCheatView CarSettingsCheatView
	{
		 get { } //Length: 5
	}

	public private CinemachineVirtualCamera CloseToGroundCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public DebugEntityIdView DebugEntityIdView
	{
		 get { } //Length: 5
	}

	public DebugReplicationDataBytesView DebugReplicationDataBytesView
	{
		 get { } //Length: 5
	}

	public DebugReplicationPacketsBytesView DebugReplicationPacketsBytesView
	{
		 get { } //Length: 5
	}

	public DebugShotsView DebugShotsView
	{
		 get { } //Length: 5
	}

	public private CinemachineVirtualCamera EmotionCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ExhaustSmokeVfxSpawner ExhaustSmokeVfxSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GizmosContainer GizmosContainer
	{
		 get { } //Length: 5
	}

	public private CinemachineVirtualCamera HelicopterCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public HelicopterSettingsCheatView HelicopterSettingsCheatView
	{
		 get { } //Length: 5
	}

	public private CinemachineVirtualCamera HideCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CinemachineVirtualCamera KnockoutCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ParticleSpawner ParticleSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ParticleSpawnerLate ParticleSpawnerLate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public PhysicsDebugView PhysicsDebugView
	{
		 get { } //Length: 5
	}

	public PhysicsSceneDebugRendererComponent PhysicsSceneDebugRenderer
	{
		 get { } //Length: 5
	}

	public PlayerHitBoxDebugRendererComponent PlayerHitBoxDebugRenderer
	{
		 get { } //Length: 5
	}

	public PlayerSkeletonDebugRendererComponent PlayerSkeletonDebugRenderer
	{
		 get { } //Length: 5
	}

	public private SkidTrailSpawner SkidTrailSpawner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CinemachineVirtualCamera SprintCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject UiEventObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UniversalAdditionalCameraData UniversalAdditionalCameraData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Volume Volume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CinemachineVirtualCamera WaterCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BattleScreenView() { }

	[CompilerGenerated]
	public GameObject get_AmbienceGameObject() { }

	public CinemachineAimingCameraFollow get_ArmedAimingCameraFollow() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_ArmedCharacterCamera() { }

	public BattleAssistanceDebugView get_BattleAssistanceDebugView() { }

	[CompilerGenerated]
	public MixingCamera get_BattleMixingCamera() { }

	[CompilerGenerated]
	public BulletTrailVfxSpawner get_BulletTrailVfxSpawner() { }

	[CompilerGenerated]
	public Camera get_Camera() { }

	[CompilerGenerated]
	public AnimationIKView get_CameraAnimation() { }

	[CompilerGenerated]
	public CinemachineBrain get_CameraBrain() { }

	[CompilerGenerated]
	public CarCameraView get_CarCamera() { }

	public CarSettingsCheatView get_CarSettingsCheatView() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_CloseToGroundCamera() { }

	public DebugEntityIdView get_DebugEntityIdView() { }

	public DebugReplicationDataBytesView get_DebugReplicationDataBytesView() { }

	public DebugReplicationPacketsBytesView get_DebugReplicationPacketsBytesView() { }

	public DebugShotsView get_DebugShotsView() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_EmotionCamera() { }

	[CompilerGenerated]
	public ExhaustSmokeVfxSpawner get_ExhaustSmokeVfxSpawner() { }

	public GizmosContainer get_GizmosContainer() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_HelicopterCamera() { }

	public HelicopterSettingsCheatView get_HelicopterSettingsCheatView() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_HideCamera() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_KnockoutCamera() { }

	[CompilerGenerated]
	public ParticleSpawner get_ParticleSpawner() { }

	[CompilerGenerated]
	public ParticleSpawnerLate get_ParticleSpawnerLate() { }

	public PhysicsDebugView get_PhysicsDebugView() { }

	public PhysicsSceneDebugRendererComponent get_PhysicsSceneDebugRenderer() { }

	public PlayerHitBoxDebugRendererComponent get_PlayerHitBoxDebugRenderer() { }

	public PlayerSkeletonDebugRendererComponent get_PlayerSkeletonDebugRenderer() { }

	[CompilerGenerated]
	public SkidTrailSpawner get_SkidTrailSpawner() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_SprintCamera() { }

	[CompilerGenerated]
	public GameObject get_UiEventObject() { }

	[CompilerGenerated]
	public UniversalAdditionalCameraData get_UniversalAdditionalCameraData() { }

	[CompilerGenerated]
	public Volume get_Volume() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_WaterCamera() { }

	[CompilerGenerated]
	private void set_AmbienceGameObject(GameObject value) { }

	[CompilerGenerated]
	private void set_ArmedCharacterCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_BattleMixingCamera(MixingCamera value) { }

	[CompilerGenerated]
	private void set_BulletTrailVfxSpawner(BulletTrailVfxSpawner value) { }

	[CompilerGenerated]
	private void set_Camera(Camera value) { }

	[CompilerGenerated]
	private void set_CameraAnimation(AnimationIKView value) { }

	[CompilerGenerated]
	private void set_CameraBrain(CinemachineBrain value) { }

	[CompilerGenerated]
	private void set_CarCamera(CarCameraView value) { }

	[CompilerGenerated]
	private void set_CloseToGroundCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_EmotionCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_ExhaustSmokeVfxSpawner(ExhaustSmokeVfxSpawner value) { }

	[CompilerGenerated]
	private void set_HelicopterCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_HideCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_KnockoutCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_ParticleSpawner(ParticleSpawner value) { }

	[CompilerGenerated]
	private void set_ParticleSpawnerLate(ParticleSpawnerLate value) { }

	[CompilerGenerated]
	private void set_SkidTrailSpawner(SkidTrailSpawner value) { }

	[CompilerGenerated]
	private void set_SprintCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_UiEventObject(GameObject value) { }

	[CompilerGenerated]
	private void set_UniversalAdditionalCameraData(UniversalAdditionalCameraData value) { }

	[CompilerGenerated]
	private void set_Volume(Volume value) { }

	[CompilerGenerated]
	private void set_WaterCamera(CinemachineVirtualCamera value) { }

	public void SetCameraEnabled(bool isEnabled) { }

}

