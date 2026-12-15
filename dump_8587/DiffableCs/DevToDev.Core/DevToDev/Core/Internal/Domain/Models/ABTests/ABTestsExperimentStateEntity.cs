namespace DevToDev.Core.Internal.Domain.Models.ABTests;

internal class ABTestsExperimentStateEntity : DbModel
{

	public long ExperimentId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public ABTestsExperimentMarkerEntity Involvement
	{
		 get { } //Length: 79
		 set { } //Length: 91
	}

	public bool RunAbility
	{
		 get { } //Length: 63
		 set { } //Length: 76
	}

	public long UserId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public ABTestsExperimentStateEntity() { }

	public long get_ExperimentId() { }

	public ABTestsExperimentMarkerEntity get_Involvement() { }

	public bool get_RunAbility() { }

	public long get_UserId() { }

	public void set_ExperimentId(long value) { }

	public void set_Involvement(ABTestsExperimentMarkerEntity value) { }

	public void set_RunAbility(bool value) { }

	public void set_UserId(long value) { }

}

