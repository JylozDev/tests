namespace Game.Battle.Radio;

public class RadioNotificationView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <HideNotification>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RadioNotificationView <>4__this; //Field offset: 0x20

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
		public <HideNotification>d__16(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <ShowNotification>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RadioNotificationView <>4__this; //Field offset: 0x20
		public IScheduler scheduler; //Field offset: 0x28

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
		public <ShowNotification>d__15(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <WaitTime>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RadioNotificationView <>4__this; //Field offset: 0x20
		public IScheduler scheduler; //Field offset: 0x28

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
		public <WaitTime>d__14(int <>1__state) { }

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

	private enum AnimationState : int
	{
		None = 0,
		Show = 1,
		Wait = 2,
		Hide = 3,
	}

	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _name; //Field offset: 0x28
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x30
	[SerializeField]
	private AlphaCanvasGroupTweenAnimation _alphaTween; //Field offset: 0x38
	[SerializeField]
	private LocalizedString _disableText; //Field offset: 0x40
	[SerializeField]
	private float _waitTime; //Field offset: 0x48
	private RadioStationDescription _currentStation; //Field offset: 0x50
	private AnimationState _animationState; //Field offset: 0x58
	private Coroutine _currentCoroutine; //Field offset: 0x60
	private IScheduler _scheduler; //Field offset: 0x68

	public RadioNotificationView() { }

	[CompilerGenerated]
	private bool <HideNotification>b__16_0() { }

	[CompilerGenerated]
	private bool <ShowNotification>b__15_0() { }

	public void Hide() { }

	[IteratorStateMachine(typeof(<HideNotification>d__16))]
	private IEnumerator HideNotification() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[IteratorStateMachine(typeof(<ShowNotification>d__15))]
	private IEnumerator ShowNotification(IScheduler scheduler) { }

	public void ShowStation(RadioStationDescription station, RadioStationViewDescription stationViewDescription, LocalizedString disableText, IScheduler scheduler) { }

	private void StopAll() { }

	private void SwitchStationView(RadioStationDescription station, RadioStationViewDescription stationViewDescription, LocalizedString disableText) { }

	[IteratorStateMachine(typeof(<WaitTime>d__14))]
	private IEnumerator WaitTime(IScheduler scheduler) { }

}

