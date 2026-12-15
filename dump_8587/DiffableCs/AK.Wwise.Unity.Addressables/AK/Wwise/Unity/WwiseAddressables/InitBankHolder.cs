namespace AK.Wwise.Unity.WwiseAddressables;

public class InitBankHolder : MonoBehaviour
{
	public WwiseInitBankReference InitBank; //Field offset: 0x20

	public InitBankHolder() { }

	public WwiseAddressableSoundBank GetAddressableInitBank() { }

}

