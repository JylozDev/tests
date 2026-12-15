namespace Game.Battle;

[CreateAssetMenu(fileName = "AimTargetColorViewDescription", menuName = "ScriptableObjects/ColorStyles/AimTargetColorViewDescription")]
public class AimTargetColorViewDescription : ScriptableObject
{
	[SerializeField]
	private PaletteColor _neutralColor; //Field offset: 0x18
	[SerializeField]
	private PaletteColor _friendlyColor; //Field offset: 0x20
	[SerializeField]
	private PaletteColor _dangerousColor; //Field offset: 0x28

	public AimTargetColorViewDescription() { }

	public Color GetColor(DangerousLevel dangerousLevel) { }

}

