namespace Game.Battle.EntityModel.Player;

public class PlayerPingMarkerSoundUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public MarkerViewDescriptions markerViewDescriptions; //Field offset: 0x10
		public GameObject soundEmitter; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly PlayerPingMarkModel _pingMarkModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x28
	private long _oldTs; //Field offset: 0x30

	public PlayerPingMarkerSoundUpdater(PlayerPingMarkModel pingMarkModel, INow now, GameObject soundEmitter, MarkerViewDescriptions markerViewDescriptions, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

