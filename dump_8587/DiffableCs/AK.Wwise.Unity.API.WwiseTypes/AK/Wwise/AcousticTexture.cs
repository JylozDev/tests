namespace AK.Wwise;

public class AcousticTexture : BaseType
{
	public WwiseAcousticTextureReference WwiseObjectReference; //Field offset: 0x28

	public virtual WwiseObjectReference ObjectReference
	{
		 get { } //Length: 5
		 set { } //Length: 198
	}

	public virtual WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 6
	}

	public AcousticTexture() { }

	public virtual WwiseObjectReference get_ObjectReference() { }

	public virtual WwiseObjectType get_WwiseObjectType() { }

	public virtual void set_ObjectReference(WwiseObjectReference value) { }

}

