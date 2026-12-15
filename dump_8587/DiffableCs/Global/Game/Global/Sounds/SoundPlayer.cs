namespace Game.Global.Sounds;

public class SoundPlayer : MonoBehaviour
{
	[SerializeField]
	private GameObject _soundEmitter; //Field offset: 0x20
	[SerializeField]
	private Event _startEvent; //Field offset: 0x28
	[SerializeField]
	private Event _endEvent; //Field offset: 0x30

	public SoundPlayer() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

