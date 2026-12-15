//Type is in global namespace

public class WwiseStateReference : WwiseGroupValueObjectReference
{
	[AkShowOnly]
	[SerializeField]
	private WwiseStateGroupReference WwiseStateGroupReference; //Field offset: 0x30

	public virtual WwiseObjectReference GroupObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType GroupWwiseObjectType
	{
		 get { } //Length: 6
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public WwiseStateReference() { }

	public virtual WwiseObjectReference get_GroupObjectReference() { }

	public virtual WwiseObjectType get_GroupWwiseObjectType() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public virtual void set_GroupObjectReference(WwiseObjectReference value) { }

}

