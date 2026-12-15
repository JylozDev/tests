namespace Game.Battle.Entities.Player.Updaters;

public class AimPointerIconView : MonoBehaviour
{
	internal enum IconState : int
	{
		None = 0,
		Kill = 1,
		Armor = 2,
	}

	[SerializeField]
	private StateElementBase _iconState; //Field offset: 0x20
	[SerializeField]
	private Animation _armorBreakAnimation; //Field offset: 0x28
	[SerializeField]
	private Image _armorIcon; //Field offset: 0x30
	private bool _isArmorAnimPlay; //Field offset: 0x38

	public AimPointerIconView() { }

	public void PlayArmorBreak() { }

	public void SetScale(float scale) { }

	public void SetState(IconState state) { }

	public void UpdateArmor() { }

}

