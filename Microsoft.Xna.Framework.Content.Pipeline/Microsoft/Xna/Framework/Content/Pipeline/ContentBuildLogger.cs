using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x0200008C RID: 140
	public abstract class ContentBuildLogger
	{
		// Token: 0x060002C5 RID: 709
		public abstract void LogMessage(string message, params object[] messageArgs);

		// Token: 0x060002C6 RID: 710
		public abstract void LogImportantMessage(string message, params object[] messageArgs);

		// Token: 0x060002C7 RID: 711
		public abstract void LogWarning(string helpLink, ContentIdentity contentIdentity, string message, params object[] messageArgs);

		// Token: 0x060002C8 RID: 712 RVA: 0x0001265C File Offset: 0x00011A5C
		public void PushFile(string filename)
		{
			this.fileStack.Push(filename);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00012678 File Offset: 0x00011A78
		public void PopFile()
		{
			this.fileStack.Pop();
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00012694 File Offset: 0x00011A94
		// (set) Token: 0x060002CB RID: 715 RVA: 0x000126A8 File Offset: 0x00011AA8
		public string LoggerRootDirectory
		{
			get
			{
				return this.loggerRootDirectory;
			}
			set
			{
				this.loggerRootDirectory = value;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000126BC File Offset: 0x00011ABC
		protected string GetCurrentFilename(ContentIdentity contentIdentity)
		{
			if (contentIdentity != null && !string.IsNullOrEmpty(contentIdentity.SourceFilename))
			{
				return ContentBuildLogger.GetRelativeFilename(contentIdentity.SourceFilename, this.loggerRootDirectory);
			}
			if (this.fileStack.Count > 0)
			{
				return ContentBuildLogger.GetRelativeFilename(this.fileStack.Peek(), this.loggerRootDirectory);
			}
			return null;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00012714 File Offset: 0x00011B14
		private static string GetRelativeFilename(string filename, string rootDirectory)
		{
			string text = rootDirectory;
			if (string.IsNullOrEmpty(text))
			{
				text = Path.GetFullPath("./");
			}
			if (filename.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				return filename.Substring(text.Length);
			}
			return filename;
		}

		// Token: 0x040001C8 RID: 456
		private Stack<string> fileStack = new Stack<string>();

		// Token: 0x040001C9 RID: 457
		private string loggerRootDirectory;
	}
}
