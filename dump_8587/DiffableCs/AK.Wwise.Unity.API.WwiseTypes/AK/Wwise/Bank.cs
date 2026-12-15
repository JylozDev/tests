namespace AK.Wwise;

public class Bank : BaseType
{
	public WwiseBankReference WwiseObjectReference; //Field offset: 0x28

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public Bank() { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public virtual bool IsValid() { }

	public void Load(bool decodeBank = false, bool saveDecodedBank = false) { }

	public void LoadAsync(BankCallback callback = null) { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

	public void Unload() { }

}

