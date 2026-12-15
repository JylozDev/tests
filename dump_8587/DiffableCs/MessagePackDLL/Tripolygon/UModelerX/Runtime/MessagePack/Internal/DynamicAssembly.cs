namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal class DynamicAssembly
{
	private readonly AssemblyBuilder assemblyBuilder; //Field offset: 0x10
	private readonly ModuleBuilder moduleBuilder; //Field offset: 0x18
	private readonly object gate; //Field offset: 0x20

	public DynamicAssembly(string moduleName) { }

	public TypeBuilder DefineType(string name, TypeAttributes attr) { }

	public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent) { }

	public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent, Type[] interfaces) { }

}

