using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.IO;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000685 RID: 1669
	public class UIResourcePackInfoButton<T> : UITextPanel<T>
	{
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x006140F1 File Offset: 0x006122F1
		// (set) Token: 0x06003AA8 RID: 15016 RVA: 0x006140F9 File Offset: 0x006122F9
		public ResourcePack ResourcePack
		{
			get
			{
				return this._resourcePack;
			}
			set
			{
				this._resourcePack = value;
			}
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x00614102 File Offset: 0x00612302
		public UIResourcePackInfoButton(T text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x0061413C File Offset: 0x0061233C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._drawPanel)
			{
				CalculatedStyle dimensions = base.GetDimensions();
				int num = 10;
				int num2 = 10;
				Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, num, num, num2, num2, Color.Lerp(Color.Black, this._color, 0.8f) * 0.5f);
				if (base.IsMouseHovering)
				{
					Utils.DrawSplicedPanel(spriteBatch, this._hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, num, num, num2, num2, Color.White);
				}
			}
			base.DrawText(spriteBatch);
		}

		// Token: 0x04006987 RID: 27015
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006988 RID: 27016
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006989 RID: 27017
		private ResourcePack _resourcePack;
	}
}
