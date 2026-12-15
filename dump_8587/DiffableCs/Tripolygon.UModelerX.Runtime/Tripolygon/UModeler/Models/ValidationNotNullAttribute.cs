namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class ValidationNotNullAttribute : ValidationAttribute
{

	public ValidationNotNullAttribute() { }

	public virtual object Check(object value) { }

}

