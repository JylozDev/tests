namespace DevToDev.Core.External.Tools.Inject.Syntax;

internal interface IBindingInSyntax : IBindingSyntax, IFluentSyntax
{

	public void InSingletonScope() { }

	public void InTransientScope() { }

}

