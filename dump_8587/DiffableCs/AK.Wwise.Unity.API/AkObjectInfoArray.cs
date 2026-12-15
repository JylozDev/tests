//Type is in global namespace

public class AkObjectInfoArray : AkBaseArray<AkObjectInfo>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkObjectInfoArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkObjectInfo other) { }

	protected virtual AkObjectInfo CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

