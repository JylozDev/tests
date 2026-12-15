//Type is in global namespace

public class AkGeometryInstanceParams : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool BypassPortalSubtraction
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool IsSolid
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkWorldTransform PositionAndOrientation
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	public Vector3 Scale
	{
		 get { } //Length: 113
		 set { } //Length: 113
	}

	public bool UseForReflectionAndDiffraction
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkGeometryInstanceParams(IntPtr cPtr, bool cMemoryOwn) { }

	public AkGeometryInstanceParams() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_BypassPortalSubtraction() { }

	public bool get_IsSolid() { }

	public AkWorldTransform get_PositionAndOrientation() { }

	public Vector3 get_Scale() { }

	public bool get_UseForReflectionAndDiffraction() { }

	internal static IntPtr getCPtr(AkGeometryInstanceParams obj) { }

	public void set_BypassPortalSubtraction(bool value) { }

	public void set_IsSolid(bool value) { }

	public void set_PositionAndOrientation(AkWorldTransform value) { }

	public void set_Scale(Vector3 value) { }

	public void set_UseForReflectionAndDiffraction(bool value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

