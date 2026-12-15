namespace UnityEngine.Rendering;

internal struct CPUPerCameraInstanceData : IDisposable
{
	public struct PerCameraInstanceDataArrays : IDisposable
	{
		internal UnsafeList<Byte> meshLods; //Field offset: 0x0
		internal UnsafeList<Byte> crossFades; //Field offset: 0x18

		public bool IsCreated
		{
			 get { } //Length: 65
		}

		public PerCameraInstanceDataArrays(int initCapacity) { }

		public override void Dispose() { }

		public bool get_IsCreated() { }

		internal void Grow(int previousCapacity, int newCapacity) { }

		internal void Remove(int index, int lastIndex) { }

		internal void SetDefault(int index) { }

	}

	public const byte k_InvalidByteData = 255; //Field offset: 0x0
	public NativeParallelHashMap<Int32, PerCameraInstanceDataArrays> perCameraData; //Field offset: 0x0
	private NativeArray<Int32> m_StructData; //Field offset: 0x10

	public int cameraCount
	{
		 get { } //Length: 57
	}

	public int instancesCapacity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int instancesLength
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public void AllocateCameras(NativeArray<EntityId> cameraIDs) { }

	public void DeallocateCameras(NativeArray<EntityId> cameraIDs) { }

	public override void Dispose() { }

	public int get_cameraCount() { }

	public int get_instancesCapacity() { }

	public int get_instancesLength() { }

	internal void Grow(int newCapacity) { }

	public void IncreaseInstanceCount() { }

	public void Initialize(int initCapacity) { }

	public void Remove(int index) { }

	public void set_instancesCapacity(int value) { }

	public void set_instancesLength(int value) { }

	public void SetDefault(int index) { }

}

