namespace AK.Wwise.Unity.WwiseAddressables;

public class WwiseInitBankReference : ScriptableObject
{
	public const string InitBankName = "Init"; //Field offset: 0x0
	public WwiseAddressableSoundBank AddressableBank; //Field offset: 0x18

	public WwiseInitBankReference() { }

}

