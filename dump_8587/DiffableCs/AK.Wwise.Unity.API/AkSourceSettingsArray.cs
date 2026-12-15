//Type is in global namespace

public class AkSourceSettingsArray : AkBaseArray<AkSourceSettings>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 64
	}

	public AkSourceSettingsArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkSourceSettings other) { }

	protected virtual AkSourceSettings CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual void DefaultConstructAtIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

