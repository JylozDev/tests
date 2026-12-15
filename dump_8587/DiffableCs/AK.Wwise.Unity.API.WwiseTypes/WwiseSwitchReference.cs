//Type is in global namespace

public class WwiseSwitchReference : WwiseGroupValueObjectReference
{
	[AkShowOnly]
	[SerializeField]
	private WwiseSwitchGroupReference WwiseSwitchGroupReference; //Field offset: 0x30

	public virtual WwiseObjectReference GroupObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 458
	}

	public virtual WwiseObjectType GroupWwiseObjectType
	{
		 get { } //Length: 6
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public WwiseSwitchReference() { }

	public virtual WwiseObjectReference get_GroupObjectReference() { }

	public virtual WwiseObjectType get_GroupWwiseObjectType() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public virtual void set_GroupObjectReference(WwiseObjectReference value) { }

}

