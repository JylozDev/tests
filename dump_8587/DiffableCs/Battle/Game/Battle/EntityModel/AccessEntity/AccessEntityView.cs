namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityView : MonoBehaviour
{
	private readonly int _startTrigger; //Field offset: 0x20
	private readonly int _resetTrigger; //Field offset: 0x24
	private readonly int _progress; //Field offset: 0x28
	private readonly int _hasAccess; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private Animator _animator; //Field offset: 0x40
	public Action<String> SoundEventPosted; //Field offset: 0x48
	public Action<String> SoundEventStopped; //Field offset: 0x50

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AccessEntityView() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	public void PlayReset() { }

	public void PlayStart() { }

	public void PostEvent(string key) { }

	public void ResetToIdle() { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	public void SetHasAccess(bool value) { }

	public void SetProgress(float value) { }

	public void StopEvent(string key) { }

}

