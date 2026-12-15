namespace ClientCore.Models.DelayedResponsesModel;

public interface IDelayedResponsesModel
{

	public void Clear() { }

	public void ResponseReceived(int requestId, IBinaryReadStream stream) { }

	public void Update() { }

	public IAwaiter<DelayedResponse`1<T>> WaitResponse(int requestId, ISerializer<T> serializer) { }

}

