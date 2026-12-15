namespace Game.Battle.TrafficLights;

public class TrafficLightSystemsUpdater : IUpdater
{
	private struct TrafficLightItem
	{
		public TrafficLightSystemType SystemType; //Field offset: 0x0
		public TrafficLightType Type; //Field offset: 0x4
		public Material Material; //Field offset: 0x8

		public TrafficLightItem(TrafficLightSystemType systemType, TrafficLightType type, Material material) { }

	}

	private readonly RegularGrid _regularGrid; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly TrafficLightViewDescriptions _trafficLightViewDescriptions; //Field offset: 0x20
	private readonly float _radius; //Field offset: 0x28
	private readonly INow _serverNow; //Field offset: 0x30
	private readonly Dictionary<Int32, TrafficLightItem> _items; //Field offset: 0x38
	private readonly List<TrafficLightTypedMaterial> _clonedTypedMaterials; //Field offset: 0x40
	private readonly List<Int32> _updaterIds; //Field offset: 0x48
	private int _cellX; //Field offset: 0x50
	private int _cellY; //Field offset: 0x54
	private TrafficLightSignalType _forwardLightSignal; //Field offset: 0x58
	private TrafficLightSignalType _oncomingLightSignal; //Field offset: 0x5C

	public TrafficLightSystemsUpdater(RegularGrid regularGrid, IBattleEntitiesModel battleEntitiesModel, List<TrafficLightSystem> trafficLightSystems, TrafficLightViewDescriptions trafficLightViewDescriptions, float radius, INow serverNow, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private void GetCurrentTrafficLightSignal(out TrafficLightSignalType forward, out TrafficLightSignalType oncoming) { }

	private TrafficLightSignalType GetTrafficLightSignalTypeByTime(long time) { }

	public override void Update() { }

	private void UpdateMaterials(TrafficLightSignalType forwardLightSignal, TrafficLightSignalType oncomingLightSignal) { }

}

