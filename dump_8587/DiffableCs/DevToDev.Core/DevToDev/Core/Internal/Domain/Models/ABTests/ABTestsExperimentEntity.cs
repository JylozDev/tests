namespace DevToDev.Core.Internal.Domain.Models.ABTests;

internal class ABTestsExperimentEntity : DbModel
{

	public long CompletionDate
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public IReadOnlyList<ABTestsExperimentConditionEntity> Conditions
	{
		 get { } //Length: 79
		 set { } //Length: 91
	}

	public long CreationDate
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long ExperimentId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public bool IsTesting
	{
		 get { } //Length: 63
		 set { } //Length: 76
	}

	public IReadOnlyList<ABTestsExperimentParameterEntity> Parameters
	{
		 get { } //Length: 79
		 set { } //Length: 91
	}

	public long ProjectId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long UpdateDate
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public ABTestsExperimentEntity() { }

	public long get_CompletionDate() { }

	public IReadOnlyList<ABTestsExperimentConditionEntity> get_Conditions() { }

	public long get_CreationDate() { }

	public long get_ExperimentId() { }

	public bool get_IsTesting() { }

	public IReadOnlyList<ABTestsExperimentParameterEntity> get_Parameters() { }

	public long get_ProjectId() { }

	public long get_UpdateDate() { }

	public void set_CompletionDate(long value) { }

	public void set_Conditions(IReadOnlyList<ABTestsExperimentConditionEntity> value) { }

	public void set_CreationDate(long value) { }

	public void set_ExperimentId(long value) { }

	public void set_IsTesting(bool value) { }

	public void set_Parameters(IReadOnlyList<ABTestsExperimentParameterEntity> value) { }

	public void set_ProjectId(long value) { }

	public void set_UpdateDate(long value) { }

}

