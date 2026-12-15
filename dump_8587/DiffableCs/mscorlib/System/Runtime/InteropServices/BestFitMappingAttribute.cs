namespace System.Runtime.InteropServices;

[AttributeUsage(1037, Inherited = False)]
[ComVisible(True)]
public sealed class BestFitMappingAttribute : Attribute
{
	internal bool _bestFitMapping; //Field offset: 0x10

	public BestFitMappingAttribute(bool BestFitMapping) { }

}

