namespace DevToDev.Core.Internal.Domain.Models.ABTests;

internal class ABTestsProjectEntity : DbModel
{

	public long ExperimentsVersion
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long ProjectId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public ABTestsUserPropertiesEntity UserProperties
	{
		 get { } //Length: 79
		 set { } //Length: 91
	}

	public ABTestsProjectEntity() { }

	public long get_ExperimentsVersion() { }

	public long get_ProjectId() { }

	public ABTestsUserPropertiesEntity get_UserProperties() { }

	public void set_ExperimentsVersion(long value) { }

	public void set_ProjectId(long value) { }

	public void set_UserProperties(ABTestsUserPropertiesEntity value) { }

}

