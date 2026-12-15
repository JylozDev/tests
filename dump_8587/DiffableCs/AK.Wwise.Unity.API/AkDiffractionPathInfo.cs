//Type is in global namespace

public class AkDiffractionPathInfo : IDisposable
{
	public const uint kMaxNodes = 8; //Field offset: 0x0
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float diffraction
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkVector64 emitterPos
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public float gain
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public uint nodeCount
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public float obstructionValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float occlusionValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float totLength
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float transmissionLoss
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkWorldTransform virtualPos
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	internal AkDiffractionPathInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkDiffractionPathInfo() { }

	public void Clone(AkDiffractionPathInfo other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_diffraction() { }

	public AkVector64 get_emitterPos() { }

	public float get_gain() { }

	public uint get_nodeCount() { }

	public float get_obstructionValue() { }

	public float get_occlusionValue() { }

	public float get_totLength() { }

	public float get_transmissionLoss() { }

	public AkWorldTransform get_virtualPos() { }

	public float GetAngles(uint idx) { }

	internal static IntPtr getCPtr(AkDiffractionPathInfo obj) { }

	public Vector3 GetNodes(uint idx) { }

	public ulong GetPortals(uint idx) { }

	public ulong GetRooms(uint idx) { }

	public static int GetSizeOf() { }

	public void set_diffraction(float value) { }

	public void set_emitterPos(AkVector64 value) { }

	public void set_gain(float value) { }

	public void set_nodeCount(uint value) { }

	public void set_obstructionValue(float value) { }

	public void set_occlusionValue(float value) { }

	public void set_totLength(float value) { }

	public void set_transmissionLoss(float value) { }

	public void set_virtualPos(AkWorldTransform value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

