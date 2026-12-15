namespace DevToDev.Core.External.Tools.Inject.Syntax;

internal interface IBindingRoot : IFluentSyntax
{

	public void AddBinding(IBinding binding) { }

}

