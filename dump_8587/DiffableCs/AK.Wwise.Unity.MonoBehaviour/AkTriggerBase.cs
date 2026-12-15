//Type is in global namespace

public abstract class AkTriggerBase : MonoBehaviour
{
	internal sealed class Trigger : MulticastDelegate
	{

		public Trigger(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(GameObject in_gameObject, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(GameObject in_gameObject) { }

	}

	public Trigger triggerDelegate; //Field offset: 0x20

	protected AkTriggerBase() { }

	public static Dictionary<UInt32, String> GetAllDerivedTypes() { }

}

