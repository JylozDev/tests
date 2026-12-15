namespace Tripolygon.UModelerX.Runtime.MessagePack;

public interface IMessagePackSerializationCallbackReceiver
{

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}

