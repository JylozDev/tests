namespace Utils.UiState;

public class StateTypedImageInfo : StateImageInfo
{
	[SerializeField]
	private Type _type; //Field offset: 0x48

	public Type Type
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public StateTypedImageInfo() { }

	public virtual void Apply(Image target) { }

	public Type get_Type() { }

	public void set_Type(Type value) { }

	public virtual void Take(Image target) { }

}

