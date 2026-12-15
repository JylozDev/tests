namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class ValidationSetAttribute : ValidationAttribute
{
	private readonly Object[] items; //Field offset: 0x10

	public ValidationSetAttribute() { }

	public ValidationSetAttribute(Object[] items) { }

	public virtual object Check(object value) { }

	public override IEnumerable GetItems() { }

}

