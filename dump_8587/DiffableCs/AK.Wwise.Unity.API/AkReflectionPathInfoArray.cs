//Type is in global namespace

public class AkReflectionPathInfoArray : AkBaseArray<AkReflectionPathInfo>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkReflectionPathInfoArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkReflectionPathInfo other) { }

	protected virtual AkReflectionPathInfo CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

