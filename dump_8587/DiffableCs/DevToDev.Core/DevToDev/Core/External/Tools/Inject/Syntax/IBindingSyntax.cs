namespace DevToDev.Core.External.Tools.Inject.Syntax;

internal interface IBindingSyntax : IFluentSyntax
{

	public IBinding Binding
	{
		 get { } //Length: 0
	}

	public IBinding get_Binding() { }

}

