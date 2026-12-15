namespace AK.Wwise.Unity.WwiseAddressables;

public class WwiseBankPerPlatformEntry
{
	public string WwisePlatform; //Field offset: 0x10
	public Dictionary<String, AssetReferenceWwiseBankData> LocalizedBanks; //Field offset: 0x18
	public Dictionary<String, StreamingMediaList> LocalizedStreamingMedia; //Field offset: 0x20
	public String[] LocalizedBankKeys; //Field offset: 0x28
	public AssetReferenceWwiseBankData[] LocalizedBanksValues; //Field offset: 0x30
	public String[] LocalizedStreamingMediaKeys; //Field offset: 0x38
	public LocalizedStreamingMediaList LocalizedStreamingMediaValues; //Field offset: 0x40

	public WwiseBankPerPlatformEntry() { }

	public void Deserialize() { }

}

