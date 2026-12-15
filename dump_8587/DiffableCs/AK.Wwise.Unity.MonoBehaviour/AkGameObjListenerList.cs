//Type is in global namespace

public class AkGameObjListenerList : BaseListenerList
{
	private AkGameObj akGameObj; //Field offset: 0x20
	[SerializeField]
	public List<AkAudioListener> initialListenerList; //Field offset: 0x28
	[SerializeField]
	public bool useDefaultListeners; //Field offset: 0x30

	public AkGameObjListenerList() { }

	public virtual bool Add(AkAudioListener listener) { }

	public void Init(AkGameObj akGameObj) { }

	public virtual bool Remove(AkAudioListener listener) { }

	public void SetUseDefaultListeners(bool useDefault) { }

}

