namespace DevToDev.Core.External.Tools.Inject;

internal interface IInjectKernel : IResolutionRoot, IBindingRoot, IFluentSyntax
{

	public void Load(IInjectModule[] module) { }

	public void ReleaseHostedObjects() { }

}

