//Type is in global namespace

public class AkTriangleArray : AkBaseArray<AkTriangle>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkTriangleArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkTriangle other) { }

	protected virtual AkTriangle CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

