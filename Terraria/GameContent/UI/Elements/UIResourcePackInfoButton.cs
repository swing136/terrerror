using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.IO;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000848 RID: 2120
	public class UIResourcePackInfoButton<T> : UITextPanel<T>
	{
		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06004247 RID: 16967 RVA: 0x0063E80E File Offset: 0x0063CA0E
		// (set) Token: 0x06004248 RID: 16968 RVA: 0x0063E816 File Offset: 0x0063CA16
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

		// Token: 0x06004249 RID: 16969 RVA: 0x0063E81F File Offset: 0x0063CA1F
		public UIResourcePackInfoButton(T text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x0063E858 File Offset: 0x0063CA58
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

		// Token: 0x04006D81 RID: 28033
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006D82 RID: 28034
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006D83 RID: 28035
		private ResourcePack _resourcePack;
	}
}
