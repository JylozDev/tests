namespace Mono.Data.Sqlite;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False, AllowMultiple = True)]
public sealed class SqliteFunctionAttribute : Attribute
{
	private string _name; //Field offset: 0x10
	private int _arguments; //Field offset: 0x18
	private FunctionType _functionType; //Field offset: 0x1C
	internal Type _instanceType; //Field offset: 0x20

	public int Arguments
	{
		 get { } //Length: 4
	}

	public FunctionType FuncType
	{
		 get { } //Length: 4
	}

	public string Name
	{
		 get { } //Length: 5
	}

	public int get_Arguments() { }

	public FunctionType get_FuncType() { }

	public string get_Name() { }

}

