namespace Tripolygon.UModelerX.Runtime;

internal class ShaderValidationSetAttribute : ValidationSetAttribute
{

	public ShaderValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

}

