using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B5 RID: 1717
	public class UITextPanel<T> : UIPanel
	{
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06003BFB RID: 15355 RVA: 0x0061DE08 File Offset: 0x0061C008
		public bool IsLarge
		{
			get
			{
				return this._isLarge;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x0061DE10 File Offset: 0x0061C010
		// (set) Token: 0x06003BFD RID: 15357 RVA: 0x0061DE18 File Offset: 0x0061C018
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

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06003BFE RID: 15358 RVA: 0x0061DE21 File Offset: 0x0061C021
		// (set) Token: 0x06003BFF RID: 15359 RVA: 0x0061DE29 File Offset: 0x0061C029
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

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06003C00 RID: 15360 RVA: 0x0061DE32 File Offset: 0x0061C032
		public Vector2 TextSize
		{
			get
			{
				return this._textSize;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06003C01 RID: 15361 RVA: 0x0061DE3A File Offset: 0x0061C03A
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

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06003C02 RID: 15362 RVA: 0x0061DE60 File Offset: 0x0061C060
		// (set) Token: 0x06003C03 RID: 15363 RVA: 0x0061DE68 File Offset: 0x0061C068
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

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06003C04 RID: 15364 RVA: 0x0061DE71 File Offset: 0x0061C071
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

		// Token: 0x06003C05 RID: 15365 RVA: 0x0061DE90 File Offset: 0x0061C090
		public UITextPanel(T text, float textScale = 1f, bool large = false)
		{
			this.SetText(text, textScale, large);
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x0061DEDF File Offset: 0x0061C0DF
		public override void Recalculate()
		{
			this.SetText(this._text, this._textScale, this._isLarge);
			base.Recalculate();
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x0061DEFF File Offset: 0x0061C0FF
		public void SetText(T text)
		{
			this.SetText(text, this._textScale, this._isLarge);
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x0061DF14 File Offset: 0x0061C114
		public virtual void SetText(T text, float textScale, bool large)
		{
			this._text = text;
			this._textScale = textScale;
			this._isLarge = large;
			this._textSize = new Vector2(this.Font.MeasureString(text.ToString()).X, large ? 32f : 16f) * textScale;
			this.MinWidth.Set(this._textSize.X + this.PaddingLeft + this.PaddingRight, 0f);
			this.MinHeight.Set(this._textSize.Y + this.PaddingTop + this.PaddingBottom, 0f);
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x0061DFC5 File Offset: 0x0061C1C5
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._drawPanel)
			{
				base.DrawSelf(spriteBatch);
			}
			this.DrawText(spriteBatch);
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x0061DFE0 File Offset: 0x0061C1E0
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

		// Token: 0x06003C0B RID: 15371 RVA: 0x0061E060 File Offset: 0x0061C260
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

		// Token: 0x06003C0C RID: 15372 RVA: 0x0061E0C8 File Offset: 0x0061C2C8
		protected void DrawText(SpriteBatch spriteBatch, string text, Vector2 position, Color color)
		{
			if (this._isLarge)
			{
				Utils.DrawBorderStringBig(spriteBatch, text, position, color, this._textScale, 0f, 0f, -1);
				return;
			}
			Utils.DrawBorderString(spriteBatch, text, position, color, this._textScale, 0f, 0f, -1);
		}

		// Token: 0x04006AA5 RID: 27301
		protected T _text;

		// Token: 0x04006AA6 RID: 27302
		protected float _textScale = 1f;

		// Token: 0x04006AA7 RID: 27303
		protected Vector2 _textSize = Vector2.Zero;

		// Token: 0x04006AA8 RID: 27304
		protected bool _isLarge;

		// Token: 0x04006AA9 RID: 27305
		protected Color _color = Color.White;

		// Token: 0x04006AAA RID: 27306
		protected bool _drawPanel = true;

		// Token: 0x04006AAB RID: 27307
		public float TextHAlign = 0.5f;

		// Token: 0x04006AAC RID: 27308
		public bool HideContents;

		// Token: 0x04006AAD RID: 27309
		private string _asterisks;
	}
}
