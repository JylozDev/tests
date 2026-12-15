namespace Tripolygon.UModelerX.Runtime;

internal class GenAIUpscalerValidationSetAttribute : ValidationSetAttribute
{

	public GenAIUpscalerValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

	public static void SetUpscalerList(String[] items) { }

}

