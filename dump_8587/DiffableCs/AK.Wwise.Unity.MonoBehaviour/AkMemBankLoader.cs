//Type is in global namespace

public class AkMemBankLoader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <LoadFile>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AkMemBankLoader <>4__this; //Field offset: 0x20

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
		public <LoadFile>d__14(int <>1__state) { }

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

	private const int WaitMs = 50; //Field offset: 0x0
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT = 16; //Field offset: 0x0
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK = 15; //Field offset: 0x0
	public string bankName; //Field offset: 0x20
	public bool isLocalizedBank; //Field offset: 0x28
	private string m_bankPath; //Field offset: 0x30
	[HideInInspector]
	public uint ms_bankID; //Field offset: 0x38
	private IntPtr ms_pInMemoryBankPtr; //Field offset: 0x40
	private GCHandle ms_pinnedArray; //Field offset: 0x48
	private UnityWebRequest ms_www; //Field offset: 0x50

	public AkMemBankLoader() { }

	private uint AllocateAlignedBuffer(Byte[] data) { }

	private void DoLoadBank(string in_bankPath) { }

	[IteratorStateMachine(typeof(<LoadFile>d__14))]
	private IEnumerator LoadFile() { }

	public void LoadLocalizedBank(string in_bankFilename) { }

	public void LoadNonLocalizedBank(string in_bankFilename) { }

	private void OnDestroy() { }

	private void Start() { }

}

