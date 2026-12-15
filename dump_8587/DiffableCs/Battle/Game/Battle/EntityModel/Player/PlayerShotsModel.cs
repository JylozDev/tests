namespace Game.Battle.EntityModel.Player;

public class PlayerShotsModel
{
	public const int Limit = 2; //Field offset: 0x0
	public readonly Queue<ValueTuple`4<ShotArgs, ShotResult[], WeaponDescription, Int32>> Items; //Field offset: 0x10

	public PlayerShotsModel() { }

}

