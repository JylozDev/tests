//Type is in global namespace

public class AkRoomParams : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkRoomDistanceBehavior DistanceBehavior
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public Vector3 Front
	{
		 get { } //Length: 207
		 set { } //Length: 207
	}

	public uint ReverbAuxBus
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public float ReverbLevel
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float RoomGameObj_AuxSendLevelToSelf
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public bool RoomGameObj_KeepRegistered
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public float RoomPriority
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float TransmissionLoss
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public Vector3 Up
	{
		 get { } //Length: 207
		 set { } //Length: 207
	}

	internal AkRoomParams(IntPtr cPtr, bool cMemoryOwn) { }

	public AkRoomParams() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkRoomDistanceBehavior get_DistanceBehavior() { }

	public Vector3 get_Front() { }

	public uint get_ReverbAuxBus() { }

	public float get_ReverbLevel() { }

	public float get_RoomGameObj_AuxSendLevelToSelf() { }

	public bool get_RoomGameObj_KeepRegistered() { }

	public float get_RoomPriority() { }

	public float get_TransmissionLoss() { }

	public Vector3 get_Up() { }

	internal static IntPtr getCPtr(AkRoomParams obj) { }

	public void set_DistanceBehavior(AkRoomDistanceBehavior value) { }

	public void set_Front(Vector3 value) { }

	public void set_ReverbAuxBus(uint value) { }

	public void set_ReverbLevel(float value) { }

	public void set_RoomGameObj_AuxSendLevelToSelf(float value) { }

	public void set_RoomGameObj_KeepRegistered(bool value) { }

	public void set_RoomPriority(float value) { }

	public void set_TransmissionLoss(float value) { }

	public void set_Up(Vector3 value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

