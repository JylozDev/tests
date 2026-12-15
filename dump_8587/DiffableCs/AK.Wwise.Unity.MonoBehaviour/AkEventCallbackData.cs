//Type is in global namespace

public class AkEventCallbackData : ScriptableObject
{
	public List<Int32> callbackFlags; //Field offset: 0x18
	public List<String> callbackFunc; //Field offset: 0x20
	public List<GameObject> callbackGameObj; //Field offset: 0x28
	public int uFlags; //Field offset: 0x30

	public AkEventCallbackData() { }

}

