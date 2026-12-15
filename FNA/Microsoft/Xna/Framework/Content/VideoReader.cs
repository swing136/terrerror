using System;
using System.IO;
using Microsoft.Xna.Framework.Media;
using MonoGame.Utilities;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200013E RID: 318
	internal class VideoReader : ContentTypeReader<Video>
	{
		// Token: 0x06001797 RID: 6039 RVA: 0x0003B5E8 File Offset: 0x000397E8
		protected internal override Video Read(ContentReader input, Video existingInstance)
		{
			string text = FileHelpers.ResolveRelativePath(Path.Combine(input.ContentManager.RootDirectoryFullPath, input.AssetName), input.ReadObject<string>());
			string text2 = VideoReader.Normalize(text.Substring(0, text.Length - 4));
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2;
			}
			int durationMS = input.ReadObject<int>();
			int width = input.ReadObject<int>();
			int height = input.ReadObject<int>();
			float framesPerSecond = input.ReadObject<float>();
			VideoSoundtrackType soundtrackType = (VideoSoundtrackType)input.ReadObject<int>();
			return new Video(text, input.ContentManager.GetGraphicsDevice(), durationMS, width, height, framesPerSecond, soundtrackType);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0003B678 File Offset: 0x00039878
		private static string Normalize(string fileName)
		{
			if (File.Exists(fileName))
			{
				return fileName;
			}
			foreach (string str in VideoReader.supportedExtensions)
			{
				string text = fileName + str;
				if (File.Exists(text))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x04000AC2 RID: 2754
		internal static readonly string[] supportedExtensions = new string[]
		{
			".ogv",
			".ogg"
		};
	}
}
