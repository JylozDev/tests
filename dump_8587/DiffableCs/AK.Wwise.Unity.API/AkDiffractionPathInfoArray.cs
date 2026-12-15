//Type is in global namespace

public class AkDiffractionPathInfoArray : AkBaseArray<AkDiffractionPathInfo>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkDiffractionPathInfoArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkDiffractionPathInfo other) { }

	protected virtual AkDiffractionPathInfo CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

