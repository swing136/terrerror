using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000849 RID: 2121
	public class UISelectableTextPanel<T> : UITextPanel<T>
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600424B RID: 16971 RVA: 0x0063E912 File Offset: 0x0063CB12
		// (set) Token: 0x0600424C RID: 16972 RVA: 0x0063E91A File Offset: 0x0063CB1A
		public Func<UISelectableTextPanel<T>, bool> IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				this._isSelected = value;
			}
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x0063E923 File Offset: 0x0063CB23
		public UISelectableTextPanel(T text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x0063E95C File Offset: 0x0063CB5C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._drawPanel)
			{
				CalculatedStyle dimensions = base.GetDimensions();
				int num = 4;
				int num2 = 10;
				int num3 = 10;
				Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, num2, num2, num3, num3, Color.Lerp(Color.Black, this._color, 0.8f) * 0.5f);
				if (this.IsSelected != null && this.IsSelected(this))
				{
					Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X + num, (int)dimensions.Y + num, (int)dimensions.Width - num * 2, (int)dimensions.Height - num * 2, num2, num2, num3, num3, Color.Lerp(this._color, Color.White, 0.7f) * 0.5f);
				}
				if (base.IsMouseHovering)
				{
					Utils.DrawSplicedPanel(spriteBatch, this._hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, num2, num2, num3, num3, Color.White);
				}
			}
			base.DrawText(spriteBatch);
		}

		// Token: 0x04006D84 RID: 28036
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006D85 RID: 28037
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006D86 RID: 28038
		private Func<UISelectableTextPanel<T>, bool> _isSelected;
	}
}
