namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public abstract class ValidationAttribute : Attribute
{

	protected ValidationAttribute() { }

	public abstract object Check(object value) { }

}

