using System;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000089 RID: 137
	internal sealed class BuildRequest : IEquatable<BuildRequest>
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0001228C File Offset: 0x0001168C
		public override bool Equals(object obj)
		{
			BuildRequest buildRequest = obj as BuildRequest;
			return buildRequest != null && this.Equals(buildRequest);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000122AC File Offset: 0x000116AC
		public bool Equals(BuildRequest other)
		{
			return string.Equals(this.SourceFilename, other.SourceFilename, StringComparison.OrdinalIgnoreCase) && object.Equals(this.ImporterName, other.ImporterName) && object.Equals(this.ProcessorName, other.ProcessorName) && object.Equals(this.ProcessorParameters.GetContentAsXml(), other.ProcessorParameters.GetContentAsXml()) && this.BuildOptions == other.BuildOptions && BuildRequest.AssetNamesAreEqual(this.AssetName, other.AssetName);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00012334 File Offset: 0x00011734
		private static bool AssetNamesAreEqual(string a, string b)
		{
			return a == null || b == null || string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00012354 File Offset: 0x00011754
		public override int GetHashCode()
		{
			int num = 0;
			if (this.SourceFilename != null)
			{
				num ^= this.SourceFilename.ToUpperInvariant().GetHashCode();
			}
			if (this.ImporterName != null)
			{
				num ^= this.ImporterName.GetHashCode();
			}
			if (this.ProcessorName != null)
			{
				num ^= this.ProcessorName.GetHashCode();
			}
			num ^= this.ProcessorParameters.GetContentAsXml().GetHashCode();
			return num ^ this.BuildOptions.GetHashCode();
		}

		// Token: 0x040001BB RID: 443
		[ContentSerializer(ElementName = "Source", AllowNull = false)]
		public string SourceFilename;

		// Token: 0x040001BC RID: 444
		[ContentSerializer(ElementName = "Name", Optional = true)]
		public string AssetName;

		// Token: 0x040001BD RID: 445
		[ContentSerializer(ElementName = "Importer", Optional = true)]
		public string ImporterName;

		// Token: 0x040001BE RID: 446
		[ContentSerializer(ElementName = "Processor", Optional = true)]
		public string ProcessorName;

		// Token: 0x040001BF RID: 447
		[ContentSerializer(ElementName = "Parameters", Optional = true)]
		public readonly OpaqueDataDictionary ProcessorParameters = new OpaqueDataDictionary();

		// Token: 0x040001C0 RID: 448
		[ContentSerializer(ElementName = "Options")]
		public BuildOptions BuildOptions;
	}
}
