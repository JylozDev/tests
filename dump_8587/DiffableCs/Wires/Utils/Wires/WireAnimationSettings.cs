namespace Utils.Wires;

[CreateAssetMenu(fileName = "WireAnimationSettings", menuName = "ScriptableObjects/Wires/WireAnimationSettings")]
public class WireAnimationSettings : ScriptableObject
{
	public AnimationCurve WindStrengthCurve; //Field offset: 0x18

	public WireAnimationSettings() { }

}

