namespace Game.Battle.Cinematic;

public class LocationIntroCinematicView : MonoBehaviour
{
	private bool _exitCameraClipStartInitialized; //Field offset: 0x20
	private Nullable<Double> _exitCameraClipStart; //Field offset: 0x28
	private double _exitCameraClipDuration; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <DisableDefaultLocationName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <ViewDynamicEntities>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[SerializeField]
	private float <LocationNameIntroDelay>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private PlayableDirector <IntroPlayable>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private double <LeftTimeIntroWhenHideTextInfo>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera[] <IntroCameras>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <ExitCamera>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <ExitCameraOffset>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterView <Male>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterView <Female>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private StartGamePersonalInformation <PersonalInformation>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("Sound")]
	[SerializeField]
	private Event <SoundEvent>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Event <SkipSoundEvent>k__BackingField; //Field offset: 0x98

	public private bool DisableDefaultLocationName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private CinemachineVirtualCamera ExitCamera
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Vector3 ExitCameraOffset
	{
		[CompilerGenerated]
		private get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private SkinCenterCharacterView Female
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public bool HasCharacter
	{
		 get { } //Length: 145
	}

	public bool HasExitTransition
	{
		 get { } //Length: 80
	}

	private CinemachineVirtualCamera[] IntroCameras
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PlayableDirector IntroPlayable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private double LeftTimeIntroWhenHideTextInfo
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float LocationNameIntroDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private SkinCenterCharacterView Male
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StartGamePersonalInformation PersonalInformation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SkipSoundEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SoundEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private bool ViewDynamicEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LocationIntroCinematicView() { }

	public void BindCameraBrain(CinemachineBrain cameraBrain) { }

	public bool BindScreenFader(Image screenFader) { }

	[CompilerGenerated]
	public bool get_DisableDefaultLocationName() { }

	[CompilerGenerated]
	private CinemachineVirtualCamera get_ExitCamera() { }

	[CompilerGenerated]
	private Vector3 get_ExitCameraOffset() { }

	[CompilerGenerated]
	public SkinCenterCharacterView get_Female() { }

	public bool get_HasCharacter() { }

	public bool get_HasExitTransition() { }

	[CompilerGenerated]
	private CinemachineVirtualCamera[] get_IntroCameras() { }

	[CompilerGenerated]
	public PlayableDirector get_IntroPlayable() { }

	[CompilerGenerated]
	public double get_LeftTimeIntroWhenHideTextInfo() { }

	[CompilerGenerated]
	public float get_LocationNameIntroDelay() { }

	[CompilerGenerated]
	public SkinCenterCharacterView get_Male() { }

	[CompilerGenerated]
	public StartGamePersonalInformation get_PersonalInformation() { }

	[CompilerGenerated]
	public Event get_SkipSoundEvent() { }

	[CompilerGenerated]
	public Event get_SoundEvent() { }

	[CompilerGenerated]
	public bool get_ViewDynamicEntities() { }

	public void PrepareExitCamera(CameraState gameplayCameraState) { }

	public void ReleaseExitCamera() { }

	[CompilerGenerated]
	private void set_DisableDefaultLocationName(bool value) { }

	[CompilerGenerated]
	private void set_ExitCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_ExitCameraOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_Female(SkinCenterCharacterView value) { }

	[CompilerGenerated]
	private void set_IntroCameras(CinemachineVirtualCamera[] value) { }

	[CompilerGenerated]
	private void set_IntroPlayable(PlayableDirector value) { }

	[CompilerGenerated]
	private void set_LeftTimeIntroWhenHideTextInfo(double value) { }

	[CompilerGenerated]
	private void set_LocationNameIntroDelay(float value) { }

	[CompilerGenerated]
	private void set_Male(SkinCenterCharacterView value) { }

	[CompilerGenerated]
	private void set_PersonalInformation(StartGamePersonalInformation value) { }

	[CompilerGenerated]
	private void set_SkipSoundEvent(Event value) { }

	[CompilerGenerated]
	private void set_SoundEvent(Event value) { }

	[CompilerGenerated]
	private void set_ViewDynamicEntities(bool value) { }

	public bool ShouldPrepareExitCamera(double time) { }

	public bool ShouldReleaseExitCamera(double time) { }

	public bool ShouldShowHud(double time) { }

	private bool TryGetExitCameraClip(out double clipStart, out double clipDuration) { }

}

