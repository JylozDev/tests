namespace Game.Global.Sounds;

public class UISoundEventView : MonoBehaviour
{
	public Action<String> SoundEventPosted; //Field offset: 0x20

	public UISoundEventView() { }

	public void PostEvent(string key) { }

}

