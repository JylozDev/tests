namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcDetectUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private static readonly long _alarmToCallIconAttentionDuration; //Field offset: 0x0
	private LocationNpcDescription _locationNpcDescription; //Field offset: 0x20
	private BattleNpcModel _battleNpc; //Field offset: 0x28
	private MarkersModel _markersModel; //Field offset: 0x30
	private NpcViewDescriptions _viewDescriptions; //Field offset: 0x38
	private VigilantNpcZoneTriggerModel _cameraZoneTriggerModel; //Field offset: 0x40
	private INow _now; //Field offset: 0x48
	private SpectatorMarkerModel _spectatorModel; //Field offset: 0x50
	private bool _isVisible; //Field offset: 0x58
	private long _callEndTs; //Field offset: 0x60

	private static VigilantNpcDetectUpdater() { }

	public VigilantNpcDetectUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcDetectUpdater Init(BattleNpcModel battleNpc, MarkersModel markersModel, NpcViewDescriptions viewDescriptions, VigilantNpcZoneTriggerModel cameraZoneTriggerModel, INow now) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

