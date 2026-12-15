namespace Models.Models.CarSiren;

public class CarSirenModel
{
	private readonly IPrimitiveData<Boolean> _isEnabled; //Field offset: 0x10
	[CompilerGenerated]
	private long <DisableTs>k__BackingField; //Field offset: 0x18

	public long DisableTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public bool IsEnabled
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public CarSirenModel(IPrimitiveData<Boolean> isEnabled) { }

	[CompilerGenerated]
	public long get_DisableTs() { }

	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public void set_DisableTs(long value) { }

	public void set_IsEnabled(bool value) { }

}

