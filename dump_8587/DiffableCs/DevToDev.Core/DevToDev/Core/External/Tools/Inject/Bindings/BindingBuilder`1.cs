namespace DevToDev.Core.External.Tools.Inject.Bindings;

internal class BindingBuilder : IBindingBuilder<T>, IBindingToSyntax<T>, IBindingSyntax, IFluentSyntax, IBindingInSyntax<T>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Func<IResolutionRoot, T> expression; //Field offset: 0x0

		public <>c__DisplayClass4_0() { }

		internal object <ToSelf>b__0(IResolutionRoot resolutionRoot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Func<IResolutionRoot, TImplementation> expression; //Field offset: 0x0

		public <>c__DisplayClass5_0`1() { }

		internal object <To>b__0(IResolutionRoot resolutionRoot) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public TImplementation instance; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal object <To>b__0(IResolutionRoot resolutionRoot) { }

	}

	[CompilerGenerated]
	private readonly IBinding <Binding>k__BackingField; //Field offset: 0x0

	public override IBinding Binding
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BindingBuilder`1(IBinding binding) { }

	private override Type DevToDev.Core.External.Tools.Inject.Syntax.IFluentSyntax.GetType() { }

	[CompilerGenerated]
	public override IBinding get_Binding() { }

	public override void InSingletonScope() { }

	public override void InTransientScope() { }

	public override IBindingInSyntax<T> To(Func<IResolutionRoot, TImplementation> expression) { }

	public override void To(TImplementation instance) { }

	public override IBindingInSyntax<T> ToSelf(Func<IResolutionRoot, T> expression) { }

}

