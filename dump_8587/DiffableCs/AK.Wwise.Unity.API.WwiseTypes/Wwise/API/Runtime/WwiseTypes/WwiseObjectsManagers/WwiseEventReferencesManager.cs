namespace Wwise.API.Runtime.WwiseTypes.WwiseObjectsManagers;

public class WwiseEventReferencesManager
{
	[CompilerGenerated]
	private sealed class <SetLanguageAndReloadLocalizedBanks>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WwiseEventReferencesManager <>4__this; //Field offset: 0x20
		public List<String> eventNames; //Field offset: 0x28
		public string language; //Field offset: 0x30
		private List<WwiseEventReference> <eventReferences>5__2; //Field offset: 0x38
		private IEnumerator<WwiseEventReference> <>7__wrap2; //Field offset: 0x40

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
		public <SetLanguageAndReloadLocalizedBanks>d__7(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private static WwiseEventReferencesManager instance; //Field offset: 0x0
	private ConcurrentDictionary<String, WwiseEventReference> m_wwiseEventReferences; //Field offset: 0x10

	public private static WwiseEventReferencesManager Instance
	{
		 get { } //Length: 241
		private set { } //Length: 4
	}

	public WwiseEventReferencesManager() { }

	public void AddReference(WwiseEventReference eventReference) { }

	public static WwiseEventReferencesManager get_Instance() { }

	public void RemoveReference(WwiseEventReference eventReference) { }

	private static void set_Instance(WwiseEventReferencesManager value) { }

	[IteratorStateMachine(typeof(<SetLanguageAndReloadLocalizedBanks>d__7))]
	public IEnumerator SetLanguageAndReloadLocalizedBanks(string language, List<String> eventNames = null) { }

}

