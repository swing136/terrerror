using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000658 RID: 1624
	public class EmoteButton : UIElement
	{
		// Token: 0x06003992 RID: 14738 RVA: 0x0060D574 File Offset: 0x0060B774
		public EmoteButton(int emoteIndex)
		{
			this._texture = Main.Assets.Request<Texture2D>("Images/Extra_" + 48, 1);
			this._textureBorder = Main.Assets.Request<Texture2D>("Images/UI/EmoteBubbleBorder", 1);
			this._emoteIndex = emoteIndex;
			Rectangle frame = this.GetFrame();
			this.Width.Set((float)frame.Width, 0f);
			this.Height.Set((float)frame.Height, 0f);
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x0060D5FC File Offset: 0x0060B7FC
		private Rectangle GetFrame()
		{
			int num = (this._frameCounter >= 10) ? 1 : 0;
			return this._texture.Frame(8, EmoteBubble.EMOTE_SHEET_VERTICAL_FRAMES, this._emoteIndex % 4 * 2 + num, this._emoteIndex / 4 + 1, 0, 0);
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x0060D644 File Offset: 0x0060B844
		private void UpdateFrame()
		{
			int num = this._frameCounter + 1;
			this._frameCounter = num;
			if (num >= 20)
			{
				this._frameCounter = 0;
			}
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x0060D66D File Offset: 0x0060B86D
		public override void Update(GameTime gameTime)
		{
			this.UpdateFrame();
			base.Update(gameTime);
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x0060D67C File Offset: 0x0060B87C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Vector2 vector = dimensions.Position() + new Vector2(dimensions.Width, dimensions.Height) / 2f;
			Rectangle frame = this.GetFrame();
			Rectangle value = frame;
			value.X = this._texture.Width() / 8;
			value.Y = 0;
			Vector2 origin = frame.Size() / 2f;
			Color white = Color.White;
			Color color = Color.Black;
			if (this._hovered)
			{
				color = Main.OurFavoriteColor;
			}
			spriteBatch.Draw(this._texture.Value, vector, new Rectangle?(value), white, 0f, origin, 1f, SpriteEffects.None, 0f);
			spriteBatch.Draw(this._texture.Value, vector, new Rectangle?(frame), white, 0f, origin, 1f, SpriteEffects.None, 0f);
			spriteBatch.Draw(this._textureBorder.Value, vector - Vector2.One * 2f, null, color, 0f, origin, 1f, SpriteEffects.None, 0f);
			if (this._hovered)
			{
				string name = EmoteID.Search.GetName(this._emoteIndex);
				string cursorText = "/" + Language.GetTextValue("EmojiName." + name);
				Main.instance.MouseText(cursorText, 0, 0, -1, -1, -1, -1, 0);
			}
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x0060D7F2 File Offset: 0x0060B9F2
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._hovered = true;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x0060D817 File Offset: 0x0060BA17
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x0060D827 File Offset: 0x0060BA27
		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			EmoteBubble.MakeLocalPlayerEmote(this._emoteIndex);
			IngameFancyUI.Close(false);
		}

		// Token: 0x0400689F RID: 26783
		private Asset<Texture2D> _texture;

		// Token: 0x040068A0 RID: 26784
		private Asset<Texture2D> _textureBorder;

		// Token: 0x040068A1 RID: 26785
		private int _emoteIndex;

		// Token: 0x040068A2 RID: 26786
		private bool _hovered;

		// Token: 0x040068A3 RID: 26787
		private int _frameCounter;
	}
}
