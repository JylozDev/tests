//Type is in global namespace

public class WwiseBankReference : WwiseObjectReference
{
	[AkShowOnly]
	[SerializeField]
	private WwiseAddressableSoundBank bank; //Field offset: 0x30

	public WwiseAddressableSoundBank AddressableBank
	{
		 get { } //Length: 5
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public WwiseBankReference() { }

	public WwiseAddressableSoundBank get_AddressableBank() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

}

