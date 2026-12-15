using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000687 RID: 1671
	public class UISelectableTextPanel<T> : UITextPanel<T>
	{
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06003AC2 RID: 15042 RVA: 0x006148F8 File Offset: 0x00612AF8
		// (set) Token: 0x06003AC3 RID: 15043 RVA: 0x00614900 File Offset: 0x00612B00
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

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00614909 File Offset: 0x00612B09
		public UISelectableTextPanel(T text, float textScale = 1f, bool large = false) : base(text, textScale, large)
		{
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x00614940 File Offset: 0x00612B40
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

		// Token: 0x04006994 RID: 27028
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006995 RID: 27029
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006996 RID: 27030
		private Func<UISelectableTextPanel<T>, bool> _isSelected;
	}
}
