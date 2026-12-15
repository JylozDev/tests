namespace Game.Battle.EntityModel.Player;

public class PlayerHealthVignetteUpdater : IUpdater
{
	private readonly HealthModel _health; //Field offset: 0x10
	private readonly VignetteBloodView _vignetteView; //Field offset: 0x18
	private int _oldHp; //Field offset: 0x20
	private bool _isDeath; //Field offset: 0x24

	public PlayerHealthVignetteUpdater(HealthModel health, VignetteBloodView vignetteView) { }

	public override void Update() { }

}

