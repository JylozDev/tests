namespace Tripolygon.UModeler.Models.Descriptors;

public class MoveSnapDescriptor : UMPropertyDescriptorFloatArray
{
	private Single[] defaultMoveSnaps; //Field offset: 0x100

	public virtual object DefaultValue
	{
		 get { } //Length: 91
	}

	public MoveSnapDescriptor(PropertyInfo propertyInfo) { }

	public virtual object get_DefaultValue() { }

}

