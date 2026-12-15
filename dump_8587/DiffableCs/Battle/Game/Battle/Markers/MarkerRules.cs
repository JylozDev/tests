namespace Game.Battle.Markers;

public static class MarkerRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public MapInfoMarkerModel mapInfoMarkerModel; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal void <CreateMapInfoMarker>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public StaticMapMarkerModel markerModel; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <CreateStaticMapMarker>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public Marker3DIconModel marker3DModel; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <Create3DMarker>b__0() { }

	}

	private static readonly int _layersCollision; //Field offset: 0x0

	private static MarkerRules() { }

	public static Marker3DIconModel Create3DMarker(MapMarkerType mapMarkerType, Vector3 position, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public static void CreateMapInfoMarker(MapMarkerType mapMarkerType, Vector3 position, Vector3 markerPosition, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public static void CreateStaticMapMarker(MapMarkerType mapMarkerType, Vector3 position, BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public static long GetMinimalShowEndTsForFirstLookMarker(IFirstLookMarkerModel model, MarkerViewDescriptions markerViewDescriptions) { }

	public static bool IsVisibleByCamera(BattleCameraModel cameraModel, float maxDistance, Vector3 targetPosition) { }

}

