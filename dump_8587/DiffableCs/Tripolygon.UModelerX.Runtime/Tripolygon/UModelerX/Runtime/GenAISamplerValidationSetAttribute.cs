namespace Tripolygon.UModelerX.Runtime;

internal class GenAISamplerValidationSetAttribute : ValidationSetAttribute
{

	public GenAISamplerValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

	public static void SetSamplers(String[] samples) { }

}

