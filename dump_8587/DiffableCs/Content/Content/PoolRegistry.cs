namespace Content;

public class PoolRegistry
{
	private class Pool
	{
		public Transform Parent; //Field offset: 0x10
		public GameObject Template; //Field offset: 0x18
		public Queue<GameObject> Content; //Field offset: 0x20
		public int ReferenceCount; //Field offset: 0x28
		public IPoolCallbackReceiver CallbackReceiver; //Field offset: 0x30

		public Pool() { }

	}

	private readonly Dictionary<String, Pool> _pooledContent; //Field offset: 0x10

	public PoolRegistry() { }

	internal void DecrementReference(AssetReference reference) { }

	internal bool Exists(AssetReference reference) { }

	internal void IncrementReference(AssetReference reference) { }

	internal void Prepare(AssetReference reference, object asset, Transform parent, IEnumerable<GameObject> content, IPoolCallbackReceiver callbackReceiver) { }

	internal void Put(AssetReference reference, GameObject content) { }

	internal GameObject Take(AssetReference reference) { }

	internal GameObject Take(AssetReference reference, Transform parent) { }

	internal GameObject Take(AssetReference reference, Vector3 position, Quaternion rotation, Transform parent) { }

}

