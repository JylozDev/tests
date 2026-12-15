namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockSceneView : MonoBehaviour
{
	[CompilerGenerated]
	[Header("References")]
	[SerializeField]
	private Camera <Camera>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private CinemachineVirtualCamera _dollyCamera; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CinemachineSmoothPath <DollyPath>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PlayableDirector <PlayableDirector>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private CharacterTattooUnlockCustomizationView <MaleView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CharacterTattooUnlockCustomizationView <FemaleView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private SoundEmitterView <SoundEmitter>k__BackingField; //Field offset: 0x50
	private CinemachineTrackedDolly _trackedDolly; //Field offset: 0x58
	private CharacterSexDescription _sexDescription; //Field offset: 0x60

	private CharacterTattooUnlockCustomizationView ActiveCharacter
	{
		private get { } //Length: 165
	}

	public private Camera Camera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CinemachineSmoothPath DollyPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterTattooUnlockCustomizationView FemaleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterTattooUnlockCustomizationView MaleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PlayableDirector PlayableDirector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SoundEmitterView SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TattooUnlockSceneView() { }

	private void Awake() { }

	private CharacterTattooUnlockCustomizationView get_ActiveCharacter() { }

	[CompilerGenerated]
	public Camera get_Camera() { }

	[CompilerGenerated]
	public CinemachineSmoothPath get_DollyPath() { }

	[CompilerGenerated]
	public CharacterTattooUnlockCustomizationView get_FemaleView() { }

	[CompilerGenerated]
	public CharacterTattooUnlockCustomizationView get_MaleView() { }

	[CompilerGenerated]
	public PlayableDirector get_PlayableDirector() { }

	[CompilerGenerated]
	public SoundEmitterView get_SoundEmitter() { }

	public void Play() { }

	[CompilerGenerated]
	private void set_Camera(Camera value) { }

	[CompilerGenerated]
	private void set_DollyPath(CinemachineSmoothPath value) { }

	[CompilerGenerated]
	private void set_FemaleView(CharacterTattooUnlockCustomizationView value) { }

	[CompilerGenerated]
	private void set_MaleView(CharacterTattooUnlockCustomizationView value) { }

	[CompilerGenerated]
	private void set_PlayableDirector(PlayableDirector value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(SoundEmitterView value) { }

	public void SetActive(bool state) { }

	public void SetSexDescription(CharacterSexDescription sexDescription) { }

	public void SetTattooUnlockDescription(TattooUnlockAnimationViewDescription unlockViewDescription, Texture2D subsegmentMask) { }

	public void SetTattooUnlockProgress(float progress) { }

	public void SetTimeline(TimelineAsset timelineAsset) { }

	private void Start() { }

	public void Stop() { }

}

