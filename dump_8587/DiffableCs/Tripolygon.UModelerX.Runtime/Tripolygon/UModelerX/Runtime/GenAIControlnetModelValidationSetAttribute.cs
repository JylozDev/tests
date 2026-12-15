namespace Tripolygon.UModelerX.Runtime;

internal class GenAIControlnetModelValidationSetAttribute : ValidationSetAttribute
{

	public GenAIControlnetModelValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

	public static void SetModelList(String[] items) { }

}

