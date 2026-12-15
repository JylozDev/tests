namespace Models.Models.LocationConquestObjects;

[DefaultMember("Item")]
public class LocationConquestObjectsModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanConquestObjectPublicData> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanConquestObjectPublicData <.ctor>b__2_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ClanConquestObjectPublicData[] tempArray; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal ClanConquestObjectPublicData <.ctor>b__0() { }

	}

	private readonly ListData<ClanConquestObjectPublicData> _data; //Field offset: 0x10
	private readonly Dictionary<ClanConquestObjectTypeDescription, ClanConquestObjectPublicData> _objectTypeData; //Field offset: 0x18

	public IData Data
	{
		 get { } //Length: 5
	}

	public ClanConquestObjectPublicData Item
	{
		 get { } //Length: 83
	}

	public LocationConquestObjectsModel(LocationDescription location) { }

	public LocationConquestObjectsModel(LocationDescription location, ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> objectsData) { }

	public IData get_Data() { }

	public ClanConquestObjectPublicData get_Item(ClanConquestObjectTypeDescription objectType) { }

}

