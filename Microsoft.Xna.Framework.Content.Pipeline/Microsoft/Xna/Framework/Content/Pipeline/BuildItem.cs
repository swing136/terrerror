using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000086 RID: 134
	internal sealed class BuildItem
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001179C File Offset: 0x00010B9C
		public bool? NeedsRebuild
		{
			get
			{
				return this.needsRebuild;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000117B0 File Offset: 0x00010BB0
		public string RebuildReason
		{
			get
			{
				return this.rebuildReason;
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000117C4 File Offset: 0x00010BC4
		public void SetNeedsRebuild(string reason)
		{
			this.needsRebuild = new bool?(true);
			this.rebuildReason = reason;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000117E4 File Offset: 0x00010BE4
		public void ClearNeedsRebuild()
		{
			this.needsRebuild = new bool?(false);
		}

		// Token: 0x040001A6 RID: 422
		[ContentSerializer(FlattenContent = true)]
		public BuildRequest BuildRequest;

		// Token: 0x040001A7 RID: 423
		[ContentSerializer(ElementName = "Output", AllowNull = false)]
		public string OutputFilename;

		// Token: 0x040001A8 RID: 424
		[ContentSerializer(CollectionItemName = "Extra", AllowNull = false, FlattenContent = true)]
		public List<string> ExtraOutputFiles = new List<string>();

		// Token: 0x040001A9 RID: 425
		[ContentSerializer(ElementName = "Time")]
		public DateTime SourceTimestamp;

		// Token: 0x040001AA RID: 426
		[ContentSerializer(CollectionItemName = "Dependency", FlattenContent = true)]
		public readonly Dictionary<string, DateTime> Dependencies = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001AB RID: 427
		[ContentSerializer(CollectionItemName = "Request", FlattenContent = true)]
		public readonly CustomComparerCollection<string> Requests = new CustomComparerCollection<string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001AC RID: 428
		[ContentSerializerIgnore]
		public bool IsBuilt;

		// Token: 0x040001AD RID: 429
		[ContentSerializerIgnore]
		public bool IsWanted;

		// Token: 0x040001AE RID: 430
		private bool? needsRebuild;

		// Token: 0x040001AF RID: 431
		private string rebuildReason;
	}
}
