using System;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000A6 RID: 166
	public sealed class ExternalReference<T> : ContentItem
	{
		// Token: 0x06000366 RID: 870 RVA: 0x00015334 File Offset: 0x00014734
		public ExternalReference()
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00015348 File Offset: 0x00014748
		public ExternalReference(string filename)
		{
			if (filename != null)
			{
				this.filename = PathUtils.GetFullPath(filename);
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0001536C File Offset: 0x0001476C
		public ExternalReference(string filename, ContentIdentity relativeToContent)
		{
			if (filename != null)
			{
				if (filename.Length == 0)
				{
					throw new ArgumentNullException("filename");
				}
				if (relativeToContent == null)
				{
					throw new ArgumentNullException("relativeToContent");
				}
				if (string.IsNullOrEmpty(relativeToContent.SourceFilename))
				{
					throw new ArgumentNullException("relativeToContent.SourceFilename");
				}
				string directoryName = Path.GetDirectoryName(relativeToContent.SourceFilename);
				string path = Path.Combine(directoryName, filename);
				this.filename = PathUtils.GetFullPath(path);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000153DC File Offset: 0x000147DC
		// (set) Token: 0x0600036A RID: 874 RVA: 0x000153F0 File Offset: 0x000147F0
		public string Filename
		{
			get
			{
				return this.filename;
			}
			set
			{
				if (value != null)
				{
					PathUtils.ThrowIfPathNotAbsolute(value);
				}
				this.filename = value;
			}
		}

		// Token: 0x0400023A RID: 570
		private string filename;
	}
}
