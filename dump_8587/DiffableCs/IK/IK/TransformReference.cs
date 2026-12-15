namespace IK;

public class TransformReference : ISerializationCallbackReceiver
{
	[SerializeField]
	private string _transformName; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <TransformHash>k__BackingField; //Field offset: 0x18

	public private Nullable<Int32> TransformHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TransformReference() { }

	[CompilerGenerated]
	public Nullable<Int32> get_TransformHash() { }

	[CompilerGenerated]
	private void set_TransformHash(Nullable<Int32> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

