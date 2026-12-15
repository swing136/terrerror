using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000A5 RID: 165
	[Serializable]
	public class ContentIdentity
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00015240 File Offset: 0x00014640
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00015254 File Offset: 0x00014654
		[ContentSerializer(Optional = true)]
		public string SourceFilename
		{
			get
			{
				return this.sourceFilename;
			}
			set
			{
				this.sourceFilename = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00015268 File Offset: 0x00014668
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0001527C File Offset: 0x0001467C
		[ContentSerializer(Optional = true)]
		public string SourceTool
		{
			get
			{
				return this.sourceTool;
			}
			set
			{
				this.sourceTool = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00015290 File Offset: 0x00014690
		// (set) Token: 0x06000361 RID: 865 RVA: 0x000152A4 File Offset: 0x000146A4
		[ContentSerializer(Optional = true)]
		public string FragmentIdentifier
		{
			get
			{
				return this.fragmentIdentifier;
			}
			set
			{
				this.fragmentIdentifier = value;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000152B8 File Offset: 0x000146B8
		public ContentIdentity()
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000152CC File Offset: 0x000146CC
		public ContentIdentity(string sourceFilename)
		{
			this.SourceFilename = sourceFilename;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000152E8 File Offset: 0x000146E8
		public ContentIdentity(string sourceFilename, string sourceTool)
		{
			this.SourceFilename = sourceFilename;
			this.SourceTool = sourceTool;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001530C File Offset: 0x0001470C
		public ContentIdentity(string sourceFilename, string sourceTool, string fragmentIdentifier)
		{
			this.sourceFilename = sourceFilename;
			this.sourceTool = sourceTool;
			this.fragmentIdentifier = fragmentIdentifier;
		}

		// Token: 0x04000237 RID: 567
		private string sourceFilename;

		// Token: 0x04000238 RID: 568
		private string sourceTool;

		// Token: 0x04000239 RID: 569
		private string fragmentIdentifier;
	}
}
