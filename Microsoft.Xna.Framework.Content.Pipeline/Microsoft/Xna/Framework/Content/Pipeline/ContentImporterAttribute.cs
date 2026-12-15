using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000092 RID: 146
	[AttributeUsage(AttributeTargets.Class)]
	[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes")]
	[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
	[Serializable]
	public class ContentImporterAttribute : Attribute
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00012A88 File Offset: 0x00011E88
		public ContentImporterAttribute(string fileExtension) : this(new string[]
		{
			fileExtension
		})
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00012AA8 File Offset: 0x00011EA8
		public ContentImporterAttribute(params string[] fileExtensions)
		{
			if (fileExtensions == null)
			{
				throw new ArgumentNullException("fileExtensions");
			}
			foreach (string text in fileExtensions)
			{
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentNullException("extension");
				}
				if (!text.StartsWith("."))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadImporterFileExtension, new object[]
					{
						text
					}));
				}
			}
			this.fileExtensions = Array.AsReadOnly<string>(fileExtensions);
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00012B2C File Offset: 0x00011F2C
		public IEnumerable<string> FileExtensions
		{
			get
			{
				return this.fileExtensions;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00012B40 File Offset: 0x00011F40
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00012B54 File Offset: 0x00011F54
		public bool CacheImportedData
		{
			get
			{
				return this.cacheImportedData;
			}
			set
			{
				this.cacheImportedData = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00012B68 File Offset: 0x00011F68
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00012B7C File Offset: 0x00011F7C
		public virtual string DisplayName
		{
			get
			{
				return this.displayName;
			}
			set
			{
				this.displayName = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00012B90 File Offset: 0x00011F90
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x00012BA4 File Offset: 0x00011FA4
		public string DefaultProcessor
		{
			get
			{
				return this.defaultProcessor;
			}
			set
			{
				this.defaultProcessor = value;
			}
		}

		// Token: 0x040001CF RID: 463
		private IEnumerable<string> fileExtensions;

		// Token: 0x040001D0 RID: 464
		private bool cacheImportedData;

		// Token: 0x040001D1 RID: 465
		private string displayName;

		// Token: 0x040001D2 RID: 466
		private string defaultProcessor;
	}
}
