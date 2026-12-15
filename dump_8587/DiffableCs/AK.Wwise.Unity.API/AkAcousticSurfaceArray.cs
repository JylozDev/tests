//Type is in global namespace

public class AkAcousticSurfaceArray : AkBaseArray<AkAcousticSurface>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 150
	}

	public AkAcousticSurfaceArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkAcousticSurface other) { }

	protected virtual AkAcousticSurface CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

