//Type is in global namespace

public class AkExternalSourceInfoArray : AkBaseArray<AkExternalSourceInfo>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkExternalSourceInfoArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkExternalSourceInfo other) { }

	protected virtual AkExternalSourceInfo CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

	protected virtual void ReleaseAllocatedMemoryFromReferenceAtIntPtr(IntPtr address) { }

}

