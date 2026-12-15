namespace DevToDev.Core.External.Tools.Inject.Syntax;

internal interface IResolutionRoot
{

	public object Resolve(Type type, string key) { }

}

