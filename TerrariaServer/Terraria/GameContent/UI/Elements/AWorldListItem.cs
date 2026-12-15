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
	// Token: 0x020006B7 RID: 1719
	public abstract class AWorldListItem : UIPanel
	{
		// Token: 0x06003C13 RID: 15379 RVA: 0x0061E268 File Offset: 0x0061C468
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

		// Token: 0x06003C14 RID: 15380 RVA: 0x0061E324 File Offset: 0x0061C524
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

		// Token: 0x06003C15 RID: 15381 RVA: 0x0061E400 File Offset: 0x0061C600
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

		// Token: 0x06003C16 RID: 15382 RVA: 0x0061E510 File Offset: 0x0061C710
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

		// Token: 0x06003C17 RID: 15383 RVA: 0x0061E644 File Offset: 0x0061C844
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

		// Token: 0x06003C18 RID: 15384 RVA: 0x0061E6C8 File Offset: 0x0061C8C8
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

		// Token: 0x04006AB5 RID: 27317
		protected WorldFileData _data;

		// Token: 0x04006AB6 RID: 27318
		protected int _glitchFrameCounter;

		// Token: 0x04006AB7 RID: 27319
		protected int _glitchFrame;

		// Token: 0x04006AB8 RID: 27320
		protected int _glitchVariation;
	}
}
