namespace Tripolygon.UModeler.Models.Descriptors;

public class RotationSnapDescriptor : UMPropertyDescriptorFloatArray
{
	private Single[] defaultRotationSnaps; //Field offset: 0x100

	public virtual object DefaultValue
	{
		 get { } //Length: 91
	}

	public RotationSnapDescriptor(PropertyInfo propertyInfo) { }

	public virtual object get_DefaultValue() { }

}

