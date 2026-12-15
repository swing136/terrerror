using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000891 RID: 2193
	public class UITextPanel<T> : UIPanel
	{
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x0064BE04 File Offset: 0x0064A004
		public bool IsLarge
		{
			get
			{
				return this._isLarge;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x0600442D RID: 17453 RVA: 0x0064BE0C File Offset: 0x0064A00C
		// (set) Token: 0x0600442E RID: 17454 RVA: 0x0064BE14 File Offset: 0x0064A014
		public bool DrawPanel
		{
			get
			{
				return this._drawPanel;
			}
			set
			{
				this._drawPanel = value;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600442F RID: 17455 RVA: 0x0064BE1D File Offset: 0x0064A01D
		// (set) Token: 0x06004430 RID: 17456 RVA: 0x0064BE25 File Offset: 0x0064A025
		public float TextScale
		{
			get
			{
				return this._textScale;
			}
			set
			{
				this._textScale = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06004431 RID: 17457 RVA: 0x0064BE2E File Offset: 0x0064A02E
		public Vector2 TextSize
		{
			get
			{
				return this._textSize;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x0064BE36 File Offset: 0x0064A036
		public string Text
		{
			get
			{
				if (this._text != null)
				{
					return this._text.ToString();
				}
				return "";
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06004433 RID: 17459 RVA: 0x0064BE5C File Offset: 0x0064A05C
		// (set) Token: 0x06004434 RID: 17460 RVA: 0x0064BE64 File Offset: 0x0064A064
		public Color TextColor
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06004435 RID: 17461 RVA: 0x0064BE6D File Offset: 0x0064A06D
		protected DynamicSpriteFont Font
		{
			get
			{
				if (!this._isLarge)
				{
					return FontAssets.MouseText.Value;
				}
				return FontAssets.DeathText.Value;
			}
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x0064BE8C File Offset: 0x0064A08C
		public UITextPanel(T text, float textScale = 1f, bool large = false)
		{
			this.SetText(text, textScale, large);
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x0064BEDB File Offset: 0x0064A0DB
		public override void Recalculate()
		{
			this.SetText(this._text, this._textScale, this._isLarge);
			base.Recalculate();
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x0064BEFB File Offset: 0x0064A0FB
		public void SetText(T text)
		{
			this.SetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x0064BF10 File Offset: 0x0064A110
		public virtual void SetText(T text, float textScale, bool large)
		{
			this._text = text;
			this._textScale = textScale;
			this._isLarge = large;
			this._textSize = new Vector2(this.Font.MeasureString(text.ToString()).X, large ? 32f : 16f) * textScale;
			this.MinWidth.Set(this._textSize.X + this.PaddingLeft + this.PaddingRight, 0f);
			this.MinHeight.Set(this._textSize.Y + this.PaddingTop + this.PaddingBottom, 0f);
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x0064BFC1 File Offset: 0x0064A1C1
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._drawPanel)
			{
				base.DrawSelf(spriteBatch);
			}
			this.DrawText(spriteBatch);
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600443B RID: 17467 RVA: 0x0064BFDC File Offset: 0x0064A1DC
		protected virtual Vector2 TextDrawPosition
		{
			get
			{
				CalculatedStyle innerDimensions = base.GetInnerDimensions();
				Vector2 result = innerDimensions.Position();
				result.X += (innerDimensions.Width - this._textSize.X) * this.TextHAlign;
				if (this._isLarge)
				{
					result.Y -= 10f * this._textScale * this._textScale;
				}
				else
				{
					result.Y -= 2f * this._textScale;
				}
				return result;
			}
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x0064C05C File Offset: 0x0064A25C
		protected void DrawText(SpriteBatch spriteBatch)
		{
			string text = this.Text;
			if (this.HideContents)
			{
				if (this._asterisks == null || this._asterisks.Length != text.Length)
				{
					this._asterisks = new string('*', text.Length);
				}
				text = this._asterisks;
			}
			this.DrawText(spriteBatch, text, this.TextDrawPosition, this._color);
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x0064C0C4 File Offset: 0x0064A2C4
		protected void DrawText(SpriteBatch spriteBatch, string text, Vector2 position, Color color)
		{
			if (this._isLarge)
			{
				Utils.DrawBorderStringBig(spriteBatch, text, position, color, this._textScale, 0f, 0f, -1);
				return;
			}
			Utils.DrawBorderString(spriteBatch, text, position, color, this._textScale, 0f, 0f, -1);
		}

		// Token: 0x04006F27 RID: 28455
		protected T _text;

		// Token: 0x04006F28 RID: 28456
		protected float _textScale = 1f;

		// Token: 0x04006F29 RID: 28457
		protected Vector2 _textSize = Vector2.Zero;

		// Token: 0x04006F2A RID: 28458
		protected bool _isLarge;

		// Token: 0x04006F2B RID: 28459
		protected Color _color = Color.White;

		// Token: 0x04006F2C RID: 28460
		protected bool _drawPanel = true;

		// Token: 0x04006F2D RID: 28461
		public float TextHAlign = 0.5f;

		// Token: 0x04006F2E RID: 28462
		public bool HideContents;

		// Token: 0x04006F2F RID: 28463
		private string _asterisks;
	}
}
