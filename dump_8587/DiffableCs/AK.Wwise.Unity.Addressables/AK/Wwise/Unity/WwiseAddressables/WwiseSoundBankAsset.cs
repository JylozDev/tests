namespace AK.Wwise.Unity.WwiseAddressables;

[PreferBinarySerialization]
public class WwiseSoundBankAsset : WwiseAsset
{
	[SerializeField]
	public List<String> eventNames; //Field offset: 0x30
	[SerializeField]
	public bool isAutoBank; //Field offset: 0x38

	public WwiseSoundBankAsset() { }

	public string GetName() { }

	public virtual string GetRelativeFilePath() { }

}

