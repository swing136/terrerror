using System;
using System.IO;
using Microsoft.Xna.Framework.Media;
using MonoGame.Utilities;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012D RID: 301
	internal class SongReader : ContentTypeReader<Song>
	{
		// Token: 0x06001771 RID: 6001 RVA: 0x0003ACFC File Offset: 0x00038EFC
		protected internal override Song Read(ContentReader input, Song existingInstance)
		{
			string text = FileHelpers.ResolveRelativePath(Path.Combine(input.ContentManager.RootDirectoryFullPath, input.AssetName), input.ReadString());
			string text2 = SongReader.Normalize(text.Substring(0, text.Length - 4));
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2;
			}
			int durationMS = input.ReadInt32();
			return new Song(text, input.AssetName, durationMS);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0003AD60 File Offset: 0x00038F60
		private static string Normalize(string fileName)
		{
			if (File.Exists(fileName))
			{
				return fileName;
			}
			foreach (string str in SongReader.supportedExtensions)
			{
				string text = fileName + str;
				if (File.Exists(text))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x04000AC1 RID: 2753
		internal static readonly string[] supportedExtensions = new string[]
		{
			".ogg",
			".oga",
			".qoa"
		};
	}
}
