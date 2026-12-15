using System;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000085 RID: 133
	[Serializable]
	internal struct BuildCoordinatorSettings
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0001155C File Offset: 0x0001095C
		public bool MatchesPreviousSettings(BuildCoordinatorSettings other)
		{
			return this.ContentProjectGUID == other.ContentProjectGUID && this.TargetPlatform == other.TargetPlatform && this.TargetProfile == other.TargetProfile && this.CompressContent == other.CompressContent && object.Equals(this.BuildConfiguration, other.BuildConfiguration) && string.Equals(this.RootDirectory, other.RootDirectory, StringComparison.OrdinalIgnoreCase) && string.Equals(this.IntermediateDirectory, other.IntermediateDirectory, StringComparison.OrdinalIgnoreCase) && string.Equals(this.OutputDirectory, other.OutputDirectory, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00011600 File Offset: 0x00010A00
		public string GetAbsolutePath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			return Path.Combine(this.RootDirectory, path);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001162C File Offset: 0x00010A2C
		public string GetRelativePath(string path)
		{
			PathUtils.ThrowIfPathNotAbsolute(path);
			if (!path.StartsWith(this.RootDirectory, StringComparison.OrdinalIgnoreCase))
			{
				return path;
			}
			return path.Substring(this.RootDirectory.Length);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00011664 File Offset: 0x00010A64
		public void InitializePaths()
		{
			if (string.IsNullOrEmpty(this.RootDirectory))
			{
				this.RootDirectory = ".";
			}
			this.RootDirectory = PathUtils.GetFullDirectoryName(this.RootDirectory);
			this.IntermediateDirectory = this.PrepareOutputDirectory(this.IntermediateDirectory, "obj");
			this.OutputDirectory = this.PrepareOutputDirectory(this.OutputDirectory, "bin");
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000116C8 File Offset: 0x00010AC8
		private string PrepareOutputDirectory(string directory, string defaultValue)
		{
			if (string.IsNullOrEmpty(directory))
			{
				directory = string.Concat(new object[]
				{
					this.RootDirectory,
					defaultValue,
					Path.DirectorySeparatorChar,
					this.TargetPlatform,
					Path.DirectorySeparatorChar
				});
				if (!string.IsNullOrEmpty(this.BuildConfiguration))
				{
					directory = directory + this.BuildConfiguration + Path.DirectorySeparatorChar;
				}
			}
			else
			{
				directory = PathUtils.GetFullDirectoryName(directory);
			}
			PathUtils.CreateDirectory(directory);
			return directory;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00011758 File Offset: 0x00010B58
		internal string CacheFilenameWithoutDirectory
		{
			get
			{
				return "ContentPipeline-" + this.ContentProjectGUID + ".xml";
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0001177C File Offset: 0x00010B7C
		public string CacheFilename
		{
			get
			{
				return this.IntermediateDirectory + this.CacheFilenameWithoutDirectory;
			}
		}

		// Token: 0x04000198 RID: 408
		private const string defaultIntermediateDirectory = "obj";

		// Token: 0x04000199 RID: 409
		private const string defaultOutputDirectory = "bin";

		// Token: 0x0400019A RID: 410
		internal const string cacheFileHeader = "ContentPipeline-";

		// Token: 0x0400019B RID: 411
		internal const string cacheFileExtension = ".xml";

		// Token: 0x0400019C RID: 412
		public string ContentProjectGUID;

		// Token: 0x0400019D RID: 413
		public TargetPlatform TargetPlatform;

		// Token: 0x0400019E RID: 414
		public GraphicsProfile TargetProfile;

		// Token: 0x0400019F RID: 415
		public string BuildConfiguration;

		// Token: 0x040001A0 RID: 416
		public bool CompressContent;

		// Token: 0x040001A1 RID: 417
		public string RootDirectory;

		// Token: 0x040001A2 RID: 418
		public string LoggerRootDirectory;

		// Token: 0x040001A3 RID: 419
		public string IntermediateDirectory;

		// Token: 0x040001A4 RID: 420
		public string OutputDirectory;

		// Token: 0x040001A5 RID: 421
		[ContentSerializerIgnore]
		public bool RebuildAll;
	}
}
