namespace DevToDev.Core.External.Tools.Inject.Syntax;

internal interface IBindingToSyntax : IBindingSyntax, IFluentSyntax
{

	public IBindingInSyntax<T> To(Func<IResolutionRoot, TImplementation> expression) { }

	public void To(TImplementation instance) { }

	public IBindingInSyntax<T> ToSelf(Func<IResolutionRoot, T> expression) { }

}

