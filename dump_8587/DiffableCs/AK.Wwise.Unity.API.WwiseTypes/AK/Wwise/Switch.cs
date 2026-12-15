namespace AK.Wwise;

public class Switch : BaseGroupType
{
	public WwiseSwitchReference WwiseObjectReference; //Field offset: 0x38

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType WwiseObjectGroupType
	{
		 get { } //Length: 6
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public Switch() { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public virtual WwiseObjectType get_WwiseObjectGroupType() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

	public void SetValue(GameObject gameObject) { }

}

