using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000750 RID: 1872
	public class SpawnConditionBestiaryInfoElement : FilterProviderInfoElement, IBestiaryBackgroundImagePathAndColorProvider, IBestiaryPrioritizedElement
	{
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06003A76 RID: 14966 RVA: 0x005FC83B File Offset: 0x005FAA3B
		// (set) Token: 0x06003A77 RID: 14967 RVA: 0x005FC843 File Offset: 0x005FAA43
		public float OrderPriority { get; set; }

		// Token: 0x06003A78 RID: 14968 RVA: 0x005FC84C File Offset: 0x005FAA4C
		public SpawnConditionBestiaryInfoElement(string nameLanguageKey, int filterIconFrame, string backgroundImagePath = null, Color? backgroundColor = null) : base(nameLanguageKey, filterIconFrame)
		{
			this._backgroundImagePath = backgroundImagePath;
			this._backgroundColor = backgroundColor;
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x005FC865 File Offset: 0x005FAA65
		public Asset<Texture2D> GetBackgroundImage()
		{
			if (this._backgroundImagePath == null)
			{
				return null;
			}
			return Main.Assets.Request<Texture2D>(this._backgroundImagePath, 1);
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x005FC882 File Offset: 0x005FAA82
		public Color? GetBackgroundColor()
		{
			return this._backgroundColor;
		}

		// Token: 0x0400671B RID: 26395
		private string _backgroundImagePath;

		// Token: 0x0400671C RID: 26396
		private Color? _backgroundColor;
	}
}
