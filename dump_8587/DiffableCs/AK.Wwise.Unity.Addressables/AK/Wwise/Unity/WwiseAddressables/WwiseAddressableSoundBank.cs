namespace AK.Wwise.Unity.WwiseAddressables;

public class WwiseAddressableSoundBank : ScriptableObject, ISerializationCallbackReceiver
{
	internal sealed class BankLoadHandler : MulticastDelegate
	{

		public BankLoadHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[SerializeField]
	internal WwiseBankPerPlatformEntry[] m_dataPerPlatformList; //Field offset: 0x18
	[SerializeField]
	internal WwiseBankPerPlatformEntry currentPlatformAssets; //Field offset: 0x20
	internal BankLoadState loadState; //Field offset: 0x28
	internal string currentLanguage; //Field offset: 0x30
	internal uint soundbankId; //Field offset: 0x38
	internal GCHandle GCHandle; //Field offset: 0x40
	internal bool decodeBank; //Field offset: 0x48
	internal bool saveDecodedBank; //Field offset: 0x49
	internal HashSet<String> eventNames; //Field offset: 0x50
	internal int refCount; //Field offset: 0x58
	internal bool isAutoBank; //Field offset: 0x5C
	internal uint bankType; //Field offset: 0x60
	[CompilerGenerated]
	private BankLoadHandler OnBankLoaded; //Field offset: 0x68

	public event BankLoadHandler OnBankLoaded
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public uint BankType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string CurrentLanguage
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public WwiseBankPerPlatformEntry CurrentPlatformAssets
	{
		 get { } //Length: 5
	}

	public Dictionary<String, AssetReferenceWwiseBankData> Data
	{
		 get { } //Length: 27
	}

	public bool IsAutoBank
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public BankLoadState LoadState
	{
		 get { } //Length: 4
	}

	public uint SoundbankId
	{
		 get { } //Length: 4
	}

	public Dictionary<String, StreamingMediaList> StreamingMedia
	{
		 get { } //Length: 27
	}

	public WwiseAddressableSoundBank() { }

	[CompilerGenerated]
	public void add_OnBankLoaded(BankLoadHandler value) { }

	public void BroadcastBankLoaded() { }

	public uint get_BankType() { }

	public string get_CurrentLanguage() { }

	public WwiseBankPerPlatformEntry get_CurrentPlatformAssets() { }

	public Dictionary<String, AssetReferenceWwiseBankData> get_Data() { }

	public bool get_IsAutoBank() { }

	public BankLoadState get_LoadState() { }

	public uint get_SoundbankId() { }

	public Dictionary<String, StreamingMediaList> get_StreamingMedia() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	public void remove_OnBankLoaded(BankLoadHandler value) { }

	public void set_BankType(uint value) { }

	public void set_CurrentLanguage(string value) { }

	public void set_IsAutoBank(bool value) { }

}

