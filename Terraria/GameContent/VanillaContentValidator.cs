using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent
{
	// Token: 0x02000582 RID: 1410
	public class VanillaContentValidator : IContentValidator
	{
		// Token: 0x060031EA RID: 12778 RVA: 0x005CB2C4 File Offset: 0x005C94C4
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

		// Token: 0x060031EB RID: 12779 RVA: 0x005CB37C File Offset: 0x005C957C
		public bool AssetIsValid<T>(T content, string contentPath, out IRejectionReason rejectReason) where T : class
		{
			Texture2D texture2D = content as Texture2D;
			rejectReason = null;
			VanillaContentValidator.TextureMetaData textureMetaData;
			return texture2D == null || !this._info.TryGetValue(contentPath, out textureMetaData) || textureMetaData.Matches(texture2D, out rejectReason);
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x005CB3B8 File Offset: 0x005C95B8
		public HashSet<string> GetValidImageFilePaths()
		{
			return new HashSet<string>(from x in this._info
			select x.Key);
		}

		// Token: 0x04006177 RID: 24951
		public static VanillaContentValidator Instance;

		// Token: 0x04006178 RID: 24952
		private Dictionary<string, VanillaContentValidator.TextureMetaData> _info = new Dictionary<string, VanillaContentValidator.TextureMetaData>();

		// Token: 0x02000583 RID: 1411
		private struct TextureMetaData
		{
			// Token: 0x060031ED RID: 12781 RVA: 0x005CB3EC File Offset: 0x005C95EC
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

			// Token: 0x04006179 RID: 24953
			public int Width;

			// Token: 0x0400617A RID: 24954
			public int Height;
		}
	}
}
