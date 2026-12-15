namespace Game.Locations.BuildingDifficulty;

public class MapBuildingsModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocationMapBuildingView, Boolean> <>9__5_0; //Field offset: 0x8
		public static Func<LocationMapBuildingView, MapBuildingView> <>9__5_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<LocationBuildingDescription, MapBuildingView>, Vector3> <>9__5_2; //Field offset: 0x18
		public static Func<KeyValuePair`2<LocationBuildingDescription, MapBuildingView>, MapBuildingView> <>9__5_3; //Field offset: 0x20
		public static Func<LocationBuildingDescription, IEnumerable`1<LocationNpcDescription>> <>9__5_4; //Field offset: 0x28
		public static Func<LocationNpcDescription, LocationVigilantNpcDescription> <>9__5_5; //Field offset: 0x30
		public static Func<LocationVigilantNpcDescription, Int32> <>9__5_6; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "b"})]
		public static Func<LocationBuildingDescription, IEnumerable`1<ValueTuple`2<Int32, LocationBuildingDescription>>> <>9__5_7; //Field offset: 0x40
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "b"})]
		public static Func<ValueTuple`2<Int32, LocationBuildingDescription>, Int32> <>9__5_8; //Field offset: 0x48
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "b"})]
		public static Func<ValueTuple`2<Int32, LocationBuildingDescription>, LocationBuildingDescription> <>9__5_9; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__5_0(LocationMapBuildingView x) { }

		internal MapBuildingView <.ctor>b__5_1(LocationMapBuildingView x) { }

		internal Vector3 <.ctor>b__5_2(KeyValuePair<LocationBuildingDescription, MapBuildingView> x) { }

		internal MapBuildingView <.ctor>b__5_3(KeyValuePair<LocationBuildingDescription, MapBuildingView> x) { }

		internal IEnumerable<LocationNpcDescription> <.ctor>b__5_4(LocationBuildingDescription locationBuildingDescription) { }

		internal LocationVigilantNpcDescription <.ctor>b__5_5(LocationNpcDescription locationNpcDescription) { }

		internal int <.ctor>b__5_6(LocationVigilantNpcDescription locationVigilantNpcDescription) { }

		internal IEnumerable<ValueTuple`2<Int32, LocationBuildingDescription>> <.ctor>b__5_7(LocationBuildingDescription b) { }

		internal int <.ctor>b__5_8(ValueTuple<Int32, LocationBuildingDescription> tuple) { }

		internal LocationBuildingDescription <.ctor>b__5_9(ValueTuple<Int32, LocationBuildingDescription> tuple) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public LocationBuildingDescription b; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal ValueTuple<Int32, LocationBuildingDescription> <.ctor>b__10(LocationNpcDescription npc) { }

	}

	private readonly LocationDescription _locationDescription; //Field offset: 0x10
	private readonly Dictionary<LocationBuildingDescription, MapBuildingView> _mapBuildings; //Field offset: 0x18
	private readonly Dictionary<Vector3, MapBuildingView> _mapBuildingsByPositions; //Field offset: 0x20
	private readonly Dictionary<Int32, LocationBuildingDescription> _buildingByEntity; //Field offset: 0x28
	private readonly Dictionary<Int32, LocationVigilantNpcDescription> _npcByEntity; //Field offset: 0x30

	public MapBuildingsModel(LocationScreenViewModel locationScreenViewModel, LocationDescription locationDescription) { }

	private LocationBuildingDescription GetKey(LocationMapBuildingView view) { }

	public bool TryGetBuildingDescription(int entityId, out LocationBuildingDescription buildingDescription) { }

	public bool TryGetMapBuildingView(LocationBuildingDescription buildingDescription, out MapBuildingView mapBuildingView) { }

	public bool TryGetMapBuildingView(Vector3 position, out MapBuildingView mapBuildingView) { }

	public bool TryGetNpcDescription(int entityId, out LocationVigilantNpcDescription npcDescription) { }

}

