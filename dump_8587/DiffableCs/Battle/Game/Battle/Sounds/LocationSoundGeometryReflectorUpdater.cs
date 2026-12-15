namespace Game.Battle.Sounds;

public class LocationSoundGeometryReflectorUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Int32> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__11_0(int _) { }

	}

	private const int _regularGridCellSize = 50; //Field offset: 0x0
	private const int _regularGridEnableRadius = 250; //Field offset: 0x0
	private const int _regularGridDisableRadius = 300; //Field offset: 0x0
	private readonly LocationSoundsModel _locationSoundsModel; //Field offset: 0x10
	private readonly RegularGrid _enableRegularGrid; //Field offset: 0x18
	private readonly RegularGrid _disableRegularGrid; //Field offset: 0x20
	private readonly IUpdater[] _regularGridUpdater; //Field offset: 0x28
	private readonly Dictionary<AkSurfaceReflector, List`1<Int32>> _surfaceReflectorGridIds; //Field offset: 0x30
	private readonly Dictionary<Int32, AkSurfaceReflector> _surfaceReflectorByGridIds; //Field offset: 0x38
	private readonly Dictionary<AkSurfaceReflector, Int32> _disableCellsCount; //Field offset: 0x40
	private int _id; //Field offset: 0x48

	public LocationSoundGeometryReflectorUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	private void CreateSurfaceReflectors() { }

	private void OnStartDisableElement(int id) { }

	private void OnStartEnableElement(int id) { }

	private void OnStopDisableElement(int id) { }

	private void RemoveSurfaceReflectors() { }

	public override void Update() { }

}

