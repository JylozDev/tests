namespace Game.Battle.EntityModel.Player;

public class ReceiveDamageViewUpdater : IUpdater
{
	private readonly ReceivedDamageModel _receivedDamageModel; //Field offset: 0x10
	private readonly VignetteView _vignetteView; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly HealthModel _health; //Field offset: 0x28
	private bool _isDeath; //Field offset: 0x30

	public ReceiveDamageViewUpdater(ReceivedDamageModel receivedDamageModel, VignetteView vignetteView, TimeModel time, HealthModel health) { }

	public override void Update() { }

}

