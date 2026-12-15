namespace IK;

public abstract class PoseBoneSerialized : PoseBone<T>, ISerializationCallbackReceiver
{
	[SerializeField]
	private T _data; //Field offset: 0x0

	public T Data
	{
		 get { } //Length: 4
	}

	protected PoseBoneSerialized`1() { }

	protected override void EnsureQuaternionContinuity(ref T data) { }

	protected Quaternion EnsureQuaternionContinuity(Quaternion q) { }

	public T get_Data() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

