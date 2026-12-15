namespace Game.Battle.NetStats.StatsGraph;

public class StatsGraphUpdater : IUpdater
{
	private readonly InterpolationStatsModel _interpolationStatsModel; //Field offset: 0x10
	private readonly InputsStatsModel _inputsStatsModel; //Field offset: 0x18
	private readonly PacketStatsModel _packetStatsModel; //Field offset: 0x20
	private readonly ConnectionStatsModel _connectionStatsModel; //Field offset: 0x28
	private readonly InterpolationStatsGraphView _interpolationStatsGraphView; //Field offset: 0x30
	private readonly InputsStatsGraphView _inputsStatsGraphView; //Field offset: 0x38
	private readonly PacketStatsGraphView _packetStatsGraphView; //Field offset: 0x40
	private readonly ConnectionStatsGraphView _connectionStatsGraphView; //Field offset: 0x48

	public StatsGraphUpdater(InterpolationStatsModel interpolationStatsModel, InputsStatsModel inputsStatsModel, PacketStatsModel packetStatsModel, ConnectionStatsModel connectionStatsModel, InterpolationStatsGraphView interpolationStatsGraphView, InputsStatsGraphView inputsStatsGraphView, PacketStatsGraphView packetStatsGraphView, ConnectionStatsGraphView connectionStatsGraphView, IRegisterDisposable registerDisposable) { }

	[Conditional("DEVELOP")]
	private void DrawPacketStatsGraph() { }

	[Conditional("DEVELOP")]
	private void InitPacketStatsGraph(IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

