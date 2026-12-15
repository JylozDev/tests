namespace AK.Wwise.Unity.WwiseAddressables;

public class AkAddressableBankManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, BankHandle, BankHandle> <>9__32_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal BankHandle <LoadBank>b__32_1(string key, BankHandle existingValue) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public WwiseAddressableSoundBank bank; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal BankHandle <LoadBank>b__0(string key) { }

	}

	[CompilerGenerated]
	private struct <LoadBank>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public WwiseAddressableSoundBank bank; //Field offset: 0x20
		public bool decodeBank; //Field offset: 0x28
		public bool saveDecodedBank; //Field offset: 0x29
		public bool addToBankDictionary; //Field offset: 0x2A
		public AkAddressableBankManager <>4__this; //Field offset: 0x30
		public bool loadAsync; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadBankAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public AssetReferenceWwiseBankData bankData; //Field offset: 0x20
		public bool loadAsync; //Field offset: 0x28
		public WwiseAddressableSoundBank bank; //Field offset: 0x30
		public AkAddressableBankManager <>4__this; //Field offset: 0x38
		private AsyncOperationHandle <asyncHandle>5__2; //Field offset: 0x40
		private TaskAwaiter<Object> <>u__1; //Field offset: 0x58
		private AsyncOperationHandle<IList`1<WwiseStreamingMediaAsset>> <streamingAssetAsyncHandle>5__3; //Field offset: 0x60
		private TaskAwaiter<IList`1<WwiseStreamingMediaAsset>> <>u__2; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal struct BankHandle : IEquatable<BankHandle>
	{
		public WwiseAddressableSoundBank Bank; //Field offset: 0x0
		public uint SoundBankId; //Field offset: 0x8
		public bool IgnoreRefCount; //Field offset: 0xC
		public bool RemoveFromBankDictionary; //Field offset: 0xD
		public int RefCount; //Field offset: 0x10

		public BankHandle(WwiseAddressableSoundBank bank, bool ignoreRefCount = false, bool removeFromBankDictionary = false) { }

		public void DecRef(bool ignoreRefCount) { }

		public override bool Equals(BankHandle other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

		public void IncRef() { }

		public void UnloadBank() { }

	}

	private struct EventContainer
	{
		public string eventName; //Field offset: 0x0
		public object eventObject; //Field offset: 0x8
		public string methodName; //Field offset: 0x10
		public Object[] methodArgs; //Field offset: 0x18
		public Type[] methodArgTypes; //Field offset: 0x20

	}

	public static ConcurrentDictionary<String, WwiseAddressableSoundBank> m_AddressableBanks; //Field offset: 0x0
	public const uint INVALID_SOUND_BANK_ID = 0; //Field offset: 0x0
	public static ConcurrentDictionary<String, String> m_BanksToUnload; //Field offset: 0x8
	private static ConcurrentDictionary<UInt32, EventContainer> m_EventsToFireOnBankLoad; //Field offset: 0x10
	private static ConcurrentDictionary<String, BankHandle> m_BankHandles; //Field offset: 0x18
	private static readonly List<BankHandle> m_BanksToUnloadHandle; //Field offset: 0x20
	private static WwiseAddressableSoundBank initBank; //Field offset: 0x28
	private static AkAddressableBankManager instance; //Field offset: 0x30
	private Nullable<UInt32> m_wwiseMajorVersion; //Field offset: 0x10
	private Type m_AkEventType; //Field offset: 0x18

	public static ConcurrentDictionary<String, BankHandle> BankHandles
	{
		 get { } //Length: 79
	}

	private Type EventType
	{
		private get { } //Length: 180
	}

	public static WwiseAddressableSoundBank InitBank
	{
		 get { } //Length: 246
	}

	private bool InitBankLoaded
	{
		private get { } //Length: 172
	}

	public private static AkAddressableBankManager Instance
	{
		 get { } //Length: 227
		private set { } //Length: 55
	}

	public string WriteableMediaDirectory
	{
		 get { } //Length: 133
	}

	public uint WwiseMajorVersion
	{
		 get { } //Length: 168
	}

	private static AkAddressableBankManager() { }

	public AkAddressableBankManager() { }

	[CompilerGenerated]
	private void <LoadBankAsync>b__33_0(WwiseStreamingMediaAsset streamingMedia) { }

	public void DoUnloadBank() { }

	protected virtual void Finalize() { }

	private static WwiseAddressableSoundBank FindInitBank() { }

	private void FireEventOnBankLoad(WwiseAddressableSoundBank bank, bool skipAutoBank) { }

	public static ConcurrentDictionary<String, BankHandle> get_BankHandles() { }

	private Type get_EventType() { }

	public static WwiseAddressableSoundBank get_InitBank() { }

	private bool get_InitBankLoaded() { }

	public static AkAddressableBankManager get_Instance() { }

	public string get_WriteableMediaDirectory() { }

	public uint get_WwiseMajorVersion() { }

	public static string GetBankHandleName(WwiseAddressableSoundBank bank) { }

	public static ConcurrentDictionary<String, WwiseAddressableSoundBank> GetValidBanks() { }

	[AsyncStateMachine(typeof(<LoadBank>d__32))]
	public Task LoadBank(WwiseAddressableSoundBank bank, bool decodeBank = false, bool saveDecodedBank = false, bool addToBankDictionary = true, bool loadAsync = true) { }

	[AsyncStateMachine(typeof(<LoadBankAsync>d__33))]
	public Task LoadBankAsync(WwiseAddressableSoundBank bank, AssetReferenceWwiseBankData bankData, bool loadAsync) { }

	public bool LoadedBankContainsEvent(string eventName, uint eventId, object eventObject, string methodName, Type[] methodArgTypes, Object[] methodArgs) { }

	public void LoadInitBank(bool loadAsync = true) { }

	public void OnAutoBankLoaded(WwiseAddressableSoundBank bank) { }

	private void OnBankLoaded(WwiseAddressableSoundBank bank) { }

	public void ReloadAllBanks() { }

	private static void set_Instance(AkAddressableBankManager value) { }

	public void SetLanguageAndReloadLocalizedBanks(string language, bool parseBanks = true) { }

	public void UnloadAllBanks(bool clearBankDictionary = true) { }

	public void UnloadBank(WwiseAddressableSoundBank bank, bool ignoreRefCount = true, bool removeFromBankDictionary = true) { }

	public void UnloadInitBank() { }

}

