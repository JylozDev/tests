namespace Tripolygon.UModelerX.Runtime;

internal class UMXCommandServiceCache : MonoBehaviour
{
	[SerializeField]
	private int counter; //Field offset: 0x20
	[SerializeField]
	private List<Object> nonCommandObjects; //Field offset: 0x28
	[SerializeField]
	private UMXCommandObject[] commandObjects; //Field offset: 0x30

	public int Counter
	{
		 get { } //Length: 4
	}

	public UMXCommandServiceCache() { }

	public void Backup(int counter, UMXCommandCollection commands) { }

	public static UMXCommandServiceCache Create() { }

	public void Dispose() { }

	public int get_Counter() { }

	public void PushNonCommandObject(object nonCommand) { }

	public void Restore(Dictionary<String, UMXCommandObject> commandByName) { }

}

