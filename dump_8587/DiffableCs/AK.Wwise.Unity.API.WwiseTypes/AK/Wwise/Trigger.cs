namespace AK.Wwise;

public class Trigger : BaseType
{
	public WwiseTriggerReference WwiseObjectReference; //Field offset: 0x28

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public Trigger() { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public void Post(GameObject gameObject) { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

}

