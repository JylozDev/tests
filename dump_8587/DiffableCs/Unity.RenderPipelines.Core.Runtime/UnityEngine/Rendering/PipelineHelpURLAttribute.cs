namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = True)]
[Conditional("UNITY_EDITOR")]
public class PipelineHelpURLAttribute : HelpURLAttribute
{
	[CompilerGenerated]
	private readonly string <pipelineName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <pageName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <pageHash>k__BackingField; //Field offset: 0x38

	private string pageHash
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private string pageName
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private string pipelineName
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public virtual string URL
	{
		 get { } //Length: 18
	}

	public PipelineHelpURLAttribute(string pipelineName, string pageName, string pageHash = "") { }

	[CompilerGenerated]
	private string get_pageHash() { }

	[CompilerGenerated]
	private string get_pageName() { }

	[CompilerGenerated]
	private string get_pipelineName() { }

	public virtual string get_URL() { }

}

