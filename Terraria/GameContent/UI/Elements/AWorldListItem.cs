using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000893 RID: 2195
	public abstract class AWorldListItem : UIPanel
	{
		// Token: 0x06004444 RID: 17476 RVA: 0x0064C264 File Offset: 0x0064A464
		private void UpdateGlitchAnimation(UIElement affectedElement)
		{
			int glitchFrame = this._glitchFrame;
			int minValue = 3;
			int num = 3;
			if (this._glitchFrame == 0)
			{
				minValue = 15;
				num = 120;
			}
			int num2 = this._glitchFrameCounter + 1;
			this._glitchFrameCounter = num2;
			if (num2 >= Main.rand.Next(minValue, num + 1))
			{
				this._glitchFrameCounter = 0;
				this._glitchFrame = (this._glitchFrame + 1) % 16;
				if ((this._glitchFrame == 4 || this._glitchFrame == 8 || this._glitchFrame == 12) && Main.rand.Next(3) == 0)
				{
					this._glitchVariation = Main.rand.Next(7);
				}
			}
			(affectedElement as UIImageFramed).SetFrame(7, 16, this._glitchVariation, this._glitchFrame, 0, 0);
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x0064C320 File Offset: 0x0064A520
		protected void GetDifficulty(out string expertText, out Color gameModeColor)
		{
			expertText = "";
			gameModeColor = Color.White;
			if (this._data.GameMode == 3)
			{
				expertText = Language.GetTextValue("UI.Creative");
				gameModeColor = Main.creativeModeColor;
				return;
			}
			int num = 1;
			int gameMode = this._data.GameMode;
			if (gameMode != 1)
			{
				if (gameMode == 2)
				{
					num = 3;
				}
			}
			else
			{
				num = 2;
			}
			if (this._data.ForTheWorthy)
			{
				num++;
			}
			switch (num)
			{
			case 2:
				expertText = Language.GetTextValue("UI.Expert");
				gameModeColor = Main.mcColor;
				return;
			case 3:
				expertText = Language.GetTextValue("UI.Master");
				gameModeColor = Main.hcColor;
				return;
			case 4:
				expertText = Language.GetTextValue("UI.Legendary");
				gameModeColor = Main.legendaryModeColor;
				return;
			default:
				expertText = Language.GetTextValue("UI.Normal");
				return;
			}
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x0064C3FC File Offset: 0x0064A5FC
		protected Asset<Texture2D> GetIcon()
		{
			if (this._data.ZenithWorld)
			{
				return this.GetSeedIcon("Everything", true, false);
			}
			if (this._data.DrunkWorld)
			{
				return this.GetSeedIcon("CorruptionCrimson", true, false);
			}
			if (this._data.ForTheWorthy)
			{
				return this.GetSeedIcon("FTW", true, true);
			}
			if (this._data.NotTheBees)
			{
				return this.GetSeedIcon("NotTheBees", true, true);
			}
			if (this._data.Anniversary)
			{
				return this.GetSeedIcon("Anniversary", true, true);
			}
			if (this._data.DontStarve)
			{
				return this.GetSeedIcon("DontStarve", true, true);
			}
			if (this._data.RemixWorld)
			{
				return this.GetSeedIcon("Remix", true, true);
			}
			if (this._data.NoTrapsWorld)
			{
				return this.GetSeedIcon("Traps", true, true);
			}
			if (this._data.SkyblockWorld)
			{
				return this.GetSeedIcon("Skyblock", false, false);
			}
			return this.GetSeedIcon("", true, true);
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x0064C50C File Offset: 0x0064A70C
		protected List<Asset<Texture2D>> GetIcons()
		{
			List<Asset<Texture2D>> list = new List<Asset<Texture2D>>();
			if (this._data.DrunkWorld)
			{
				list.Add(this.GetSeedIcon("CorruptionCrimson", true, false));
			}
			if (this._data.ForTheWorthy)
			{
				list.Add(this.GetSeedIcon("FTW", true, true));
			}
			if (this._data.NotTheBees)
			{
				list.Add(this.GetSeedIcon("NotTheBees", true, true));
			}
			if (this._data.Anniversary)
			{
				list.Add(this.GetSeedIcon("Anniversary", true, true));
			}
			if (this._data.DontStarve)
			{
				list.Add(this.GetSeedIcon("DontStarve", true, true));
			}
			if (this._data.RemixWorld)
			{
				list.Add(this.GetSeedIcon("Remix", true, true));
			}
			if (this._data.NoTrapsWorld)
			{
				list.Add(this.GetSeedIcon("Traps", true, true));
			}
			if (this._data.SkyblockWorld)
			{
				list.Add(this.GetSeedIcon("Skyblock", false, false));
			}
			if (list.Count > 0)
			{
				return list;
			}
			list.Add(this.GetSeedIcon("", true, true));
			return list;
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x0064C640 File Offset: 0x0064A840
		protected UIElement GetIconElement()
		{
			if (this._data.ZenithWorld)
			{
				Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/IconEverythingAnimated", 1);
				UIImageFramed uiimageFramed = new UIImageFramed(asset, asset.Frame(7, 16, 0, 0, 0, 0));
				uiimageFramed.Left = new StyleDimension(4f, 0f);
				uiimageFramed.OnUpdate += this.UpdateGlitchAnimation;
				return uiimageFramed;
			}
			return new UICyclingImage(this.GetIcons())
			{
				Left = new StyleDimension(4f, 0f)
			};
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x0064C6C4 File Offset: 0x0064A8C4
		private Asset<Texture2D> GetSeedIcon(string seed, bool hardmodeVariants = true, bool evilVariants = true)
		{
			string text = "Images/UI/Icon";
			if (hardmodeVariants)
			{
				text += (this._data.IsHardMode ? "Hallow" : "");
			}
			if (evilVariants)
			{
				text += (this._data.HasCorruption ? "Corruption" : "Crimson");
			}
			text += seed;
			return Main.Assets.Request<Texture2D>(text, 1);
		}

		// Token: 0x04006F37 RID: 28471
		protected WorldFileData _data;

		// Token: 0x04006F38 RID: 28472
		protected int _glitchFrameCounter;

		// Token: 0x04006F39 RID: 28473
		protected int _glitchFrame;

		// Token: 0x04006F3A RID: 28474
		protected int _glitchVariation;
	}
}
