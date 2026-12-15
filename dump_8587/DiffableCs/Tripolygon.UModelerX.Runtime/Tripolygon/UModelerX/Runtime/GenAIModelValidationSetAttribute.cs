namespace Tripolygon.UModelerX.Runtime;

internal class GenAIModelValidationSetAttribute : ValidationSetAttribute
{

	public GenAIModelValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

	public static void SetModels(String[] models) { }

}

