namespace Game.Battle.Entities.Npc;

public class NpcMarkersUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private Markers3DModel _markers3DModel; //Field offset: 0x28
	private BattleNpcModel _npcModel; //Field offset: 0x30
	private NpcView _battleNpcView; //Field offset: 0x38
	private NpcViewDescriptions _npcViewDescriptions; //Field offset: 0x40
	private BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private MapMarkerType _markerType; //Field offset: 0x50
	private Marker3DNpcModel _npcMarkerModel; //Field offset: 0x58
	private bool _isVisible; //Field offset: 0x60

	public NpcMarkersUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public NpcMarkersUpdater Init(BattleModel battleModel, BattleNpcModel npcModel, NpcView battleNpcView, NpcViewDescriptions npcViewDescriptions, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

