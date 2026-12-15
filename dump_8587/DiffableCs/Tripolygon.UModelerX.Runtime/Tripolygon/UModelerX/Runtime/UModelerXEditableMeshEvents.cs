namespace Tripolygon.UModelerX.Runtime;

public static class UModelerXEditableMeshEvents
{
	public static UModelerXEditableMesh ActiveCurrent; //Field offset: 0x0
	[CompilerGenerated]
	private static EventHandler ElementSelectionChanged; //Field offset: 0x8

	public static event EventHandler ElementSelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	[CompilerGenerated]
	public static void add_ElementSelectionChanged(EventHandler value) { }

	internal static void ElementSelectionChange(UModelerXEditableMesh editableMesh) { }

	[CompilerGenerated]
	public static void remove_ElementSelectionChanged(EventHandler value) { }

}

