//Type is in global namespace

public class AkDeviceDescriptionArray : AkBaseArray<AkDeviceDescription>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkDeviceDescriptionArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkDeviceDescription other) { }

	protected virtual AkDeviceDescription CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

