namespace DevToDev.Core.External.Tools.Inject;

internal interface IInjectModule
{

	public string Name
	{
		 get { } //Length: 0
	}

	public IBindingToSyntax<T> Bind(string key = null) { }

	public string get_Name() { }

	public void Load() { }

	public void OnLoad(IBindingRoot root) { }

}

