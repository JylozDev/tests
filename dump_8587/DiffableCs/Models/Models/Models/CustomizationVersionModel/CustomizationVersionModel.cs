namespace Models.Models.CustomizationVersionModel;

public class CustomizationVersionModel : ICustomizationVersionModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10

	public override int Version
	{
		 get { } //Length: 70
	}

	public CustomizationVersionModel(IPrimitiveData<Int32> data) { }

	public override void Clear() { }

	public override int get_Version() { }

	public override void Inc() { }

}

