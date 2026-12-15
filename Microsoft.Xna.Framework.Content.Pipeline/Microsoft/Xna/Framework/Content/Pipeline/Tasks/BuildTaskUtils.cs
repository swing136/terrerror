using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x020001AC RID: 428
	internal static class BuildTaskUtils
	{
		// Token: 0x06000933 RID: 2355 RVA: 0x0002D254 File Offset: 0x0002C654
		internal static string GetMetadata(ITaskItem taskItem, string key)
		{
			string metadata = taskItem.GetMetadata(key);
			if (string.IsNullOrEmpty(metadata))
			{
				return null;
			}
			return metadata;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0002D274 File Offset: 0x0002C674
		internal static ITaskItem ConvertToTaskItem(string filename)
		{
			return new TaskItem(filename);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0002D288 File Offset: 0x0002C688
		internal static ITaskItem[] ConvertToTaskItems(string[] filenames)
		{
			if (filenames == null)
			{
				return null;
			}
			return Array.ConvertAll<string, ITaskItem>(filenames, new Converter<string, ITaskItem>(BuildTaskUtils.ConvertToTaskItem));
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0002D2AC File Offset: 0x0002C6AC
		internal static TargetPlatform ConvertToPlatformEnum(string platform)
		{
			TargetPlatform result;
			try
			{
				TargetPlatform targetPlatform = (TargetPlatform)Enum.Parse(typeof(TargetPlatform), platform);
				if (!Enum.IsDefined(typeof(TargetPlatform), targetPlatform))
				{
					throw new ArgumentOutOfRangeException("platform");
				}
				result = targetPlatform;
			}
			catch (ArgumentException innerException)
			{
				List<string> list = new List<string>(Enum.GetNames(typeof(TargetPlatform)));
				string text = string.Join(", ", list.ToArray());
				throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidTargetPlatform, new object[]
				{
					platform,
					text
				}), innerException);
			}
			return result;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002D368 File Offset: 0x0002C768
		internal static GraphicsProfile ConvertToProfileEnum(string profile)
		{
			GraphicsProfile result;
			try
			{
				GraphicsProfile graphicsProfile = (GraphicsProfile)Enum.Parse(typeof(GraphicsProfile), profile);
				if (!Enum.IsDefined(typeof(GraphicsProfile), graphicsProfile))
				{
					throw new ArgumentOutOfRangeException("profile");
				}
				result = graphicsProfile;
			}
			catch (ArgumentException innerException)
			{
				List<string> list = new List<string>(Enum.GetNames(typeof(GraphicsProfile)));
				string text = string.Join(", ", list.ToArray());
				throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidTargetProfile, new object[]
				{
					profile,
					text
				}), innerException);
			}
			return result;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002D424 File Offset: 0x0002C824
		internal static OpaqueDataDictionary GetProcessorParameters(ITaskItem asset, string prefix)
		{
			OpaqueDataDictionary opaqueDataDictionary = new OpaqueDataDictionary();
			foreach (object obj in asset.MetadataNames)
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text) && text.StartsWith(prefix))
				{
					string text2 = text.Remove(0, prefix.Length);
					if (!string.IsNullOrEmpty(text2))
					{
						string text3 = BuildTaskUtils.GetMetadata(asset, text);
						if (text3 == null)
						{
							text3 = string.Empty;
						}
						opaqueDataDictionary.Add(text2, text3);
					}
				}
			}
			return opaqueDataDictionary;
		}
	}
}
