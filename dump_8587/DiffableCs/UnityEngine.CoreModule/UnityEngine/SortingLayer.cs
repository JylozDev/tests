namespace UnityEngine;

[NativeHeader("Runtime/BaseClasses/TagManager.h")]
public struct SortingLayer
{
	private int m_Id; //Field offset: 0x0

	public int id
	{
		 get { } //Length: 5
	}

	public static SortingLayer[] layers
	{
		 get { } //Length: 141
	}

	public string name
	{
		 get { } //Length: 11
	}

	public int value
	{
		 get { } //Length: 49
	}

	public int get_id() { }

	public static SortingLayer[] get_layers() { }

	public string get_name() { }

	public int get_value() { }

	[FreeFunction("GetTagManager().GetSortingLayerValueFromUniqueID")]
	public static int GetLayerValueFromID(int id) { }

	[FreeFunction("GetTagManager().GetSortingLayerIDs")]
	private static Int32[] GetSortingLayerIDsInternal() { }

	private static void GetSortingLayerIDsInternal_Injected(out BlittableArrayWrapper ret) { }

	[FreeFunction("GetTagManager().GetSortingLayerNameFromUniqueID")]
	public static string IDToName(int id) { }

	private static void IDToName_Injected(int id, out ManagedSpanWrapper ret) { }

	[FreeFunction("GetTagManager().IsSortingLayerUniqueIDValid")]
	public static bool IsValid(int id) { }

	[FreeFunction("GetTagManager().GetSortingLayerUniqueIDFromName")]
	public static int NameToID(string name) { }

	private static int NameToID_Injected(ref ManagedSpanWrapper name) { }

}

