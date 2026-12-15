namespace DevToDev.Core.Internal.Backends.Json.ABTests;

internal class ABTestsExperimentJson
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ABTestsExperimentConditionJson, ABTestsExperimentConditionEntity> <>9__28_0; //Field offset: 0x8
		public static Func<ABTestsExperimentParameterJson, ABTestsExperimentParameterEntity> <>9__28_1; //Field offset: 0x10
		public static Func<ABTestsExperimentConditionJson, String> <>9__29_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal ABTestsExperimentConditionEntity <ToEntity>b__28_0(ABTestsExperimentConditionJson x) { }

		internal ABTestsExperimentParameterEntity <ToEntity>b__28_1(ABTestsExperimentParameterJson x) { }

		internal string <ToString>b__29_0(ABTestsExperimentConditionJson x) { }

	}

	[CompilerGenerated]
	private ABTestsExperimentConditionJson[] <Conditions>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ABTestsExperimentParameterJson[] <Parameters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <CreationDate>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <UpdateDate>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <CompletionDate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsTesting>k__BackingField; //Field offset: 0x40

	[JsonProperty("completionDate")]
	public long CompletionDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonConverter(typeof(ExpirationDateConverter))]
	[JsonProperty("conditions")]
	public ABTestsExperimentConditionJson[] Conditions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("creationDate")]
	public long CreationDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonProperty("id")]
	public long Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonProperty("isTesting")]
	public bool IsTesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonProperty("parameters")]
	public ABTestsExperimentParameterJson[] Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("updateDate")]
	public long UpdateDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ABTestsExperimentJson() { }

	[CompilerGenerated]
	public long get_CompletionDate() { }

	[CompilerGenerated]
	public ABTestsExperimentConditionJson[] get_Conditions() { }

	[CompilerGenerated]
	public long get_CreationDate() { }

	[CompilerGenerated]
	public long get_Id() { }

	[CompilerGenerated]
	public bool get_IsTesting() { }

	[CompilerGenerated]
	public ABTestsExperimentParameterJson[] get_Parameters() { }

	[CompilerGenerated]
	public long get_UpdateDate() { }

	[CompilerGenerated]
	public void set_CompletionDate(long value) { }

	[CompilerGenerated]
	public void set_Conditions(ABTestsExperimentConditionJson[] value) { }

	[CompilerGenerated]
	public void set_CreationDate(long value) { }

	[CompilerGenerated]
	public void set_Id(long value) { }

	[CompilerGenerated]
	public void set_IsTesting(bool value) { }

	[CompilerGenerated]
	public void set_Parameters(ABTestsExperimentParameterJson[] value) { }

	[CompilerGenerated]
	public void set_UpdateDate(long value) { }

	public ABTestsExperimentEntity ToEntity(long projectId) { }

	public virtual string ToString() { }

}

