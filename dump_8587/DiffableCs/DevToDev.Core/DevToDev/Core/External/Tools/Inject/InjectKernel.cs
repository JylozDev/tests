namespace DevToDev.Core.External.Tools.Inject;

internal class InjectKernel : IInjectKernel, IResolutionRoot, IBindingRoot, IFluentSyntax
{
	private readonly object kernelLockObject; //Field offset: 0x10
	private readonly Dictionary<String, IInjectModule> kernelModules; //Field offset: 0x18
	private readonly Dictionary<BindingIdentifier, IBinding> kernelBindings; //Field offset: 0x20

	public InjectKernel(IInjectModule[] modules) { }

	public override void AddBinding(IBinding binding) { }

	private override Type DevToDev.Core.External.Tools.Inject.Syntax.IFluentSyntax.GetType() { }

	public override void Load(IInjectModule[] modules) { }

	public override void ReleaseHostedObjects() { }

	public override object Resolve(Type type, string key = null) { }

}

