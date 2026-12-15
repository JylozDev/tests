//Type is in global namespace

public static class AkCallbackManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, EventCallbackPackage>, EventCallbackPackage> <>9__23_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<Int32, BankCallbackPackage>, BankCallbackPackage> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal BankCallbackPackage <GetBankCallbacks>b__26_0(KeyValuePair<Int32, BankCallbackPackage> pacakge) { }

		internal EventCallbackPackage <GetEventCallbacks>b__23_0(KeyValuePair<Int32, EventCallbackPackage> pacakge) { }

	}

	internal sealed class BankCallback : MulticastDelegate
	{

		public BankCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint in_bankID, IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(uint in_bankID, IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie) { }

	}

	internal class BankCallbackPackage
	{
		public BankCallback m_Callback; //Field offset: 0x10
		public object m_Cookie; //Field offset: 0x18

		public BankCallbackPackage(BankCallback in_cb, object in_cookie) { }

	}

	internal sealed class BGMCallback : MulticastDelegate
	{

		public BGMCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(bool in_bOtherAudioPlaying, object in_Cookie, AsyncCallback callback, object object) { }

		public override AKRESULT EndInvoke(IAsyncResult result) { }

		public override AKRESULT Invoke(bool in_bOtherAudioPlaying, object in_Cookie) { }

	}

	internal class BGMCallbackPackage
	{
		public BGMCallback m_Callback; //Field offset: 0x10
		public object m_Cookie; //Field offset: 0x18

		public BGMCallbackPackage() { }

	}

	internal sealed class EventCallback : MulticastDelegate
	{

		public EventCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) { }

	}

	internal class EventCallbackPackage
	{
		public bool m_bNotifyEndOfEvent; //Field offset: 0x10
		public EventCallback m_Callback; //Field offset: 0x18
		public object m_Cookie; //Field offset: 0x20
		public uint m_playingID; //Field offset: 0x28

		public EventCallbackPackage() { }

		public static EventCallbackPackage Create(EventCallback in_cb, object in_cookie, ref uint io_Flags) { }

	}

	internal class InitializationSettings
	{
		public const bool DefaultIsLoggingEnabled = True; //Field offset: 0x0
		public bool IsLoggingEnabled; //Field offset: 0x10

		public InitializationSettings() { }

	}

	internal sealed class MonitoringCallback : MulticastDelegate
	{

		public MonitoringCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AkMonitorErrorCode in_errorCode, AkMonitorErrorLevel in_errorLevel, uint in_playingID, ulong in_gameObjID, string in_msg, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(AkMonitorErrorCode in_errorCode, AkMonitorErrorLevel in_errorLevel, uint in_playingID, ulong in_gameObjID, string in_msg) { }

	}

	[CompilerGenerated]
	private static bool <IsLoggingEnabled>k__BackingField; //Field offset: 0x0
	private static readonly AkEventCallbackInfo AkEventCallbackInfo; //Field offset: 0x8
	private static readonly AkDynamicSequenceItemCallbackInfo AkDynamicSequenceItemCallbackInfo; //Field offset: 0x10
	private static readonly AkMIDIEventCallbackInfo AkMIDIEventCallbackInfo; //Field offset: 0x18
	private static readonly AkMarkerCallbackInfo AkMarkerCallbackInfo; //Field offset: 0x20
	private static readonly AkDurationCallbackInfo AkDurationCallbackInfo; //Field offset: 0x28
	private static readonly AkMusicSyncCallbackInfo AkMusicSyncCallbackInfo; //Field offset: 0x30
	private static readonly AkMusicPlaylistCallbackInfo AkMusicPlaylistCallbackInfo; //Field offset: 0x38
	private static readonly AkAudioSourceChangeCallbackInfo AkAudioSourceChangeCallbackInfo; //Field offset: 0x40
	private static readonly AkMonitoringCallbackInfo AkMonitoringCallbackInfo; //Field offset: 0x48
	private static readonly AkBankCallbackInfo AkBankCallbackInfo; //Field offset: 0x50
	private static readonly Dictionary<Int32, EventCallbackPackage> m_mapEventCallbacks; //Field offset: 0x58
	private static readonly Dictionary<Int32, BankCallbackPackage> m_mapBankCallbacks; //Field offset: 0x60
	private static EventCallbackPackage m_LastAddedEventPackage; //Field offset: 0x68
	private static MonitoringCallback m_MonitoringCB; //Field offset: 0x70
	private static BGMCallbackPackage ms_sourceChangeCallbackPkg; //Field offset: 0x78

	private static bool IsLoggingEnabled
	{
		[CompilerGenerated]
		private get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 83
	}

	private static AkCallbackManager() { }

	[CompilerGenerated]
	private static bool get_IsLoggingEnabled() { }

	public static IEnumerable<BankCallbackPackage> GetBankCallbacks() { }

	public static IEnumerable<EventCallbackPackage> GetEventCallbacks() { }

	public static void Init(InitializationSettings settings) { }

	public static void ParseCallbackInfoMessage(ref string in_message) { }

	public static int PostCallbacks() { }

	public static void RemoveBankCallback(object in_cookie) { }

	public static void RemoveEventCallback(EventCallbackPackage in_package) { }

	public static void RemoveEventCallback(uint in_playingID) { }

	public static void RemoveEventCallbackCookie(object in_cookie) { }

	[CompilerGenerated]
	private static void set_IsLoggingEnabled(bool value) { }

	public static void SetBGMCallback(BGMCallback in_CB, object in_cookie) { }

	public static void SetLastAddedPlayingID(uint in_playingID) { }

	private static void SetLocalOutput(AkMonitorErrorLevel in_Level) { }

	public static void SetMonitoringCallback(AkMonitorErrorLevel in_Level, MonitoringCallback in_CB) { }

	public static void Term() { }

}

