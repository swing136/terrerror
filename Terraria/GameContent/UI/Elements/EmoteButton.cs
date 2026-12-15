using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000867 RID: 2151
	public class EmoteButton : UIElement
	{
		// Token: 0x06004307 RID: 17159 RVA: 0x006438C8 File Offset: 0x00641AC8
		public EmoteButton(int emoteIndex)
		{
			this._texture = Main.Assets.Request<Texture2D>("Images/Extra_" + 48, 1);
			this._textureBorder = Main.Assets.Request<Texture2D>("Images/UI/EmoteBubbleBorder", 1);
			this._emoteIndex = emoteIndex;
			Rectangle frame = this.GetFrame();
			this.Width.Set((float)frame.Width, 0f);
			this.Height.Set((float)frame.Height, 0f);
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x00643950 File Offset: 0x00641B50
		private Rectangle GetFrame()
		{
			int num = (this._frameCounter >= 10) ? 1 : 0;
			return this._texture.Frame(8, EmoteBubble.EMOTE_SHEET_VERTICAL_FRAMES, this._emoteIndex % 4 * 2 + num, this._emoteIndex / 4 + 1, 0, 0);
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x00643998 File Offset: 0x00641B98
		private void UpdateFrame()
		{
			int num = this._frameCounter + 1;
			this._frameCounter = num;
			if (num >= 20)
			{
				this._frameCounter = 0;
			}
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x006439C1 File Offset: 0x00641BC1
		public override void Update(GameTime gameTime)
		{
			this.UpdateFrame();
			base.Update(gameTime);
		}

		// Token: 0x0600430B RID: 17163 RVA: 0x006439D0 File Offset: 0x00641BD0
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

		// Token: 0x0600430C RID: 17164 RVA: 0x00643B46 File Offset: 0x00641D46
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._hovered = true;
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x00643B6B File Offset: 0x00641D6B
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x00643B7B File Offset: 0x00641D7B
		public override void LeftClick(UIMouseEvent evt)
		{
			base.LeftClick(evt);
			EmoteBubble.MakeLocalPlayerEmote(this._emoteIndex);
			IngameFancyUI.Close(false);
		}

		// Token: 0x04006E13 RID: 28179
		private Asset<Texture2D> _texture;

		// Token: 0x04006E14 RID: 28180
		private Asset<Texture2D> _textureBorder;

		// Token: 0x04006E15 RID: 28181
		private int _emoteIndex;

		// Token: 0x04006E16 RID: 28182
		private bool _hovered;

		// Token: 0x04006E17 RID: 28183
		private int _frameCounter;
	}
}
