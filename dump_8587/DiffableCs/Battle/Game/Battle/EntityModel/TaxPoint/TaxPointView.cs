namespace Game.Battle.EntityModel.TaxPoint;

public class TaxPointView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <TimerMarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private Event _cashLockTimerSoundEvent; //Field offset: 0x38
	[SerializeField]
	private Event _cashLockTimerSoundStopEvent; //Field offset: 0x40
	[SerializeField]
	private GameObject _soundEmitter; //Field offset: 0x48

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform TimerMarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TaxPointView() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public Transform get_TimerMarkerRoot() { }

	public void PostEndSound() { }

	public void PostLoopSound() { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_TimerMarkerRoot(Transform value) { }

	public void StopLoopSound() { }

}

