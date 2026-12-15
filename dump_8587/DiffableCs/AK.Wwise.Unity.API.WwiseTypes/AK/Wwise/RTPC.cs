namespace AK.Wwise;

public class RTPC : BaseType
{
	public WwiseRtpcReference WwiseObjectReference; //Field offset: 0x28

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public RTPC() { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public float GetGlobalValue() { }

	public float GetValue(GameObject gameObject) { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

	public void SetGlobalValue(float value) { }

	public void SetValue(GameObject gameObject, float value, int changeDuration = 0) { }

}

