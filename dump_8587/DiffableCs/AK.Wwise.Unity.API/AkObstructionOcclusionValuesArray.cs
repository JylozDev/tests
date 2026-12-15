//Type is in global namespace

public class AkObstructionOcclusionValuesArray : AkBaseArray<AkObstructionOcclusionValues>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkObstructionOcclusionValuesArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkObstructionOcclusionValues other) { }

	protected virtual AkObstructionOcclusionValues CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

