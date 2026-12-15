using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x0200056C RID: 1388
	public class VanillaContentValidator : IContentValidator
	{
		// Token: 0x0600319D RID: 12701 RVA: 0x005C6C8C File Offset: 0x005C4E8C
		public VanillaContentValidator(string infoFilePath)
		{
			foreach (string text in Regex.Split(Utils.ReadEmbeddedResource(infoFilePath), "\r\n|\r|\n"))
			{
				if (!text.StartsWith("//"))
				{
					string[] array2 = text.Split(new char[]
					{
						'\t'
					});
					int width;
					int height;
					if (array2.Length >= 3 && int.TryParse(array2[1], out width) && int.TryParse(array2[2], out height))
					{
						string key = array2[0].Replace('/', '\\');
						this._info[key] = new VanillaContentValidator.TextureMetaData
						{
							Width = width,
							Height = height
						};
					}
				}
			}
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x005C6D44 File Offset: 0x005C4F44
		public bool AssetIsValid<T>(T content, string contentPath, out IRejectionReason rejectReason) where T : class
		{
			Texture2D texture2D = content as Texture2D;
			rejectReason = null;
			VanillaContentValidator.TextureMetaData textureMetaData;
			return texture2D == null || !this._info.TryGetValue(contentPath, out textureMetaData) || textureMetaData.Matches(texture2D, out rejectReason);
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x005C6D80 File Offset: 0x005C4F80
		public HashSet<string> GetValidImageFilePaths()
		{
			return new HashSet<string>(from x in this._info
			select x.Key);
		}

		// Token: 0x040060F9 RID: 24825
		public static VanillaContentValidator Instance;

		// Token: 0x040060FA RID: 24826
		private Dictionary<string, VanillaContentValidator.TextureMetaData> _info = new Dictionary<string, VanillaContentValidator.TextureMetaData>();

		// Token: 0x0200056D RID: 1389
		private struct TextureMetaData
		{
			// Token: 0x060031A0 RID: 12704 RVA: 0x005C6DB4 File Offset: 0x005C4FB4
			public bool Matches(Texture2D texture, out IRejectionReason rejectReason)
			{
				if (texture.Width != this.Width || texture.Height != this.Height)
				{
					rejectReason = new ContentRejectionFromSize(this.Width, this.Height, texture.Width, texture.Height);
					return false;
				}
				rejectReason = null;
				return true;
			}

			// Token: 0x040060FB RID: 24827
			public int Width;

			// Token: 0x040060FC RID: 24828
			public int Height;
		}
	}
}
