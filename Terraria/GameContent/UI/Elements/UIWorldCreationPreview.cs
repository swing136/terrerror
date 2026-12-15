using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000866 RID: 2150
	public class UIWorldCreationPreview : UIElement
	{
		// Token: 0x06004304 RID: 17156 RVA: 0x00643528 File Offset: 0x00641728
		public UIWorldCreationPreview()
		{
			this._BorderTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewBorder", 1);
			this._BackgroundNormalTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyNormal1", 1);
			this._BackgroundExpertTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyExpert1", 1);
			this._BackgroundMasterTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyMaster1", 1);
			this._BunnyNormalTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyNormal2", 1);
			this._BunnyExpertTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyExpert2", 1);
			this._BunnyCreativeTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyCreative2", 1);
			this._BunnyMasterTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewDifficultyMaster2", 1);
			this._EvilRandomTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewEvilRandom", 1);
			this._EvilCorruptionTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewEvilCorruption", 1);
			this._EvilCrimsonTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewEvilCrimson", 1);
			this._SizeSmallTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewSizeSmall", 1);
			this._SizeMediumTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewSizeMedium", 1);
			this._SizeLargeTexture = Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/PreviewSizeLarge", 1);
			this.Width.Set((float)this._BackgroundExpertTexture.Width(), 0f);
			this.Height.Set((float)this._BackgroundExpertTexture.Height(), 0f);
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x006436A7 File Offset: 0x006418A7
		public void UpdateOption(byte difficulty, byte evil, byte size)
		{
			this._difficulty = difficulty;
			this._evil = evil;
			this._size = size;
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x006436C0 File Offset: 0x006418C0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Vector2 position = new Vector2(dimensions.X + 4f, dimensions.Y + 4f);
			Color color = Color.White;
			switch (this._difficulty)
			{
			case 0:
			case 3:
				spriteBatch.Draw(this._BackgroundNormalTexture.Value, position, Color.White);
				color = Color.White;
				break;
			case 1:
				spriteBatch.Draw(this._BackgroundExpertTexture.Value, position, Color.White);
				color = Color.DarkGray;
				break;
			case 2:
				spriteBatch.Draw(this._BackgroundMasterTexture.Value, position, Color.White);
				color = Color.DarkGray;
				break;
			}
			switch (this._size)
			{
			case 0:
				spriteBatch.Draw(this._SizeSmallTexture.Value, position, color);
				break;
			case 1:
				spriteBatch.Draw(this._SizeMediumTexture.Value, position, color);
				break;
			case 2:
				spriteBatch.Draw(this._SizeLargeTexture.Value, position, color);
				break;
			}
			switch (this._evil)
			{
			case 0:
				spriteBatch.Draw(this._EvilRandomTexture.Value, position, color);
				break;
			case 1:
				spriteBatch.Draw(this._EvilCorruptionTexture.Value, position, color);
				break;
			case 2:
				spriteBatch.Draw(this._EvilCrimsonTexture.Value, position, color);
				break;
			}
			switch (this._difficulty)
			{
			case 0:
				spriteBatch.Draw(this._BunnyNormalTexture.Value, position, color);
				break;
			case 1:
				spriteBatch.Draw(this._BunnyExpertTexture.Value, position, color);
				break;
			case 2:
				spriteBatch.Draw(this._BunnyMasterTexture.Value, position, color * 1.2f);
				break;
			case 3:
				spriteBatch.Draw(this._BunnyCreativeTexture.Value, position, color);
				break;
			}
			spriteBatch.Draw(this._BorderTexture.Value, new Vector2(dimensions.X, dimensions.Y), Color.White);
		}

		// Token: 0x04006E02 RID: 28162
		private readonly Asset<Texture2D> _BorderTexture;

		// Token: 0x04006E03 RID: 28163
		private readonly Asset<Texture2D> _BackgroundExpertTexture;

		// Token: 0x04006E04 RID: 28164
		private readonly Asset<Texture2D> _BackgroundNormalTexture;

		// Token: 0x04006E05 RID: 28165
		private readonly Asset<Texture2D> _BackgroundMasterTexture;

		// Token: 0x04006E06 RID: 28166
		private readonly Asset<Texture2D> _BunnyExpertTexture;

		// Token: 0x04006E07 RID: 28167
		private readonly Asset<Texture2D> _BunnyNormalTexture;

		// Token: 0x04006E08 RID: 28168
		private readonly Asset<Texture2D> _BunnyCreativeTexture;

		// Token: 0x04006E09 RID: 28169
		private readonly Asset<Texture2D> _BunnyMasterTexture;

		// Token: 0x04006E0A RID: 28170
		private readonly Asset<Texture2D> _EvilRandomTexture;

		// Token: 0x04006E0B RID: 28171
		private readonly Asset<Texture2D> _EvilCorruptionTexture;

		// Token: 0x04006E0C RID: 28172
		private readonly Asset<Texture2D> _EvilCrimsonTexture;

		// Token: 0x04006E0D RID: 28173
		private readonly Asset<Texture2D> _SizeSmallTexture;

		// Token: 0x04006E0E RID: 28174
		private readonly Asset<Texture2D> _SizeMediumTexture;

		// Token: 0x04006E0F RID: 28175
		private readonly Asset<Texture2D> _SizeLargeTexture;

		// Token: 0x04006E10 RID: 28176
		private byte _difficulty;

		// Token: 0x04006E11 RID: 28177
		private byte _evil;

		// Token: 0x04006E12 RID: 28178
		private byte _size;
	}
}
