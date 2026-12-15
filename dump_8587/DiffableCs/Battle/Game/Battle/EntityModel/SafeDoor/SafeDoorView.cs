namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <CloseCoroutine>d__36 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delaySeconds; //Field offset: 0x20
		public SafeDoorView <>4__this; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <CloseCoroutine>d__36(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum EnumDrillState : int
	{
		Default = 0,
		DrillIdle = 1,
		DrillWorking = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <OverlayPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private AkRoomPortal <RoomPortal>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private TweenGroup <DoorAnim>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <DrillState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TweenGroup <DrillAnim>k__BackingField; //Field offset: 0x50
	private Coroutine _animationCoroutine; //Field offset: 0x58

	public private TweenGroup DoorAnim
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TweenGroup DrillAnim
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup DrillState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsAnimationPlaying
	{
		 get { } //Length: 29
	}

	public private Transform OverlayPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AkRoomPortal RoomPortal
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

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SafeDoorView() { }

	[IteratorStateMachine(typeof(<CloseCoroutine>d__36))]
	private IEnumerator CloseCoroutine(float delaySeconds) { }

	[CompilerGenerated]
	public TweenGroup get_DoorAnim() { }

	[CompilerGenerated]
	public TweenGroup get_DrillAnim() { }

	[CompilerGenerated]
	public StateGroup get_DrillState() { }

	public bool get_IsAnimationPlaying() { }

	[CompilerGenerated]
	public Transform get_OverlayPosition() { }

	[CompilerGenerated]
	public AkRoomPortal get_RoomPortal() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	public void PlayCloseAnimation(float delaySeconds) { }

	public void PlayOpenAnimation() { }

	[CompilerGenerated]
	private void set_DoorAnim(TweenGroup value) { }

	[CompilerGenerated]
	private void set_DrillAnim(TweenGroup value) { }

	[CompilerGenerated]
	private void set_DrillState(StateGroup value) { }

	[CompilerGenerated]
	private void set_OverlayPosition(Transform value) { }

	[CompilerGenerated]
	private void set_RoomPortal(AkRoomPortal value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetDrillState(EnumDrillState enumDrillState) { }

	public void SetUnlockedState(bool isUnlocked) { }

	public void StopAnimation() { }

}

