//Type is in global namespace

public class AkMultiPosEvent
{
	public bool eventIsPlaying; //Field offset: 0x10
	public List<AkAmbient> list; //Field offset: 0x18

	public AkMultiPosEvent() { }

	public void FinishedPlaying(object in_cookie, AkCallbackType in_type, object in_info) { }

}

