namespace AK.Wwise;

public class Event : BaseType
{
	[CompilerGenerated]
	private sealed class <WaitForBankToBeLoaded>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject gameObject; //Field offset: 0x20
		public Event <>4__this; //Field offset: 0x28
		private Object[] <args>5__2; //Field offset: 0x30
		private Type[] <argTypes>5__3; //Field offset: 0x38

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
		public <WaitForBankToBeLoaded>d__10(int <>1__state) { }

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

	public WwiseEventReference WwiseObjectReference; //Field offset: 0x28
	private uint m_playingId; //Field offset: 0x30

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public uint PlayingId
	{
		 get { } //Length: 4
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public Event() { }

	public void ExecuteAction(GameObject gameObject, AkActionOnEventType actionOnEventType, int transitionDuration, AkCurveInterpolation curveInterpolation) { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public uint get_PlayingId() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public uint Post(GameObject gameObject) { }

	public uint Post(GameObject gameObject, CallbackFlags flags, EventCallback callback, object cookie = null) { }

	public uint Post(ulong gameObjectId) { }

	public uint Post(GameObject gameObject, uint flags, EventCallback callback, object cookie = null) { }

	public void PostMIDI(GameObject gameObject, AkMIDIPostArray array) { }

	public void PostMIDI(GameObject gameObject, AkMIDIPostArray array, int count) { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

	public void Stop(GameObject gameObject, int transitionDuration = 0, AkCurveInterpolation curveInterpolation = 4) { }

	public void StopMIDI() { }

	public void StopMIDI(GameObject gameObject) { }

	private void VerifyPlayingID(uint playingId) { }

	[IteratorStateMachine(typeof(<WaitForBankToBeLoaded>d__10))]
	public IEnumerator WaitForBankToBeLoaded(GameObject gameObject) { }

}

