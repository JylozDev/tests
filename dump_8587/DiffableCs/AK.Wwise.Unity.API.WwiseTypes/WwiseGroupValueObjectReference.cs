//Type is in global namespace

public abstract class WwiseGroupValueObjectReference : WwiseObjectReference
{

	public virtual string DisplayName
	{
		 get { } //Length: 171
	}

	public abstract WwiseObjectReference GroupObjectReference
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract WwiseObjectType GroupWwiseObjectType
	{
		 get { } //Length: 0
	}

	protected WwiseGroupValueObjectReference() { }

	public virtual string get_DisplayName() { }

	public abstract WwiseObjectReference get_GroupObjectReference() { }

	public abstract WwiseObjectType get_GroupWwiseObjectType() { }

	public abstract void set_GroupObjectReference(WwiseObjectReference value) { }

}

