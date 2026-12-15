using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200067D RID: 1661
	public class UIHairStyleButton : UIImageButton
	{
		// Token: 0x06003A7A RID: 14970 RVA: 0x00613230 File Offset: 0x00611430
		public UIHairStyleButton(Player player, int hairStyleId) : base(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanel", 1), null)
		{
			this._player = player;
			this.HairStyleId = hairStyleId;
			this.Width = StyleDimension.FromPixels(44f);
			this.Height = StyleDimension.FromPixels(44f);
			this._selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x006132B6 File Offset: 0x006114B6
		public void SkipRenderingContent(int timeInFrames)
		{
			this._framesToSkip = timeInFrames;
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x006132C0 File Offset: 0x006114C0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._hovered)
			{
				if (!this._soundedHover)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				this._soundedHover = true;
			}
			else
			{
				this._soundedHover = false;
			}
			Vector2 value = new Vector2(-5f, -5f);
			base.DrawSelf(spriteBatch);
			if (this._player.hair == this.HairStyleId)
			{
				spriteBatch.Draw(this._selectedBorderTexture.Value, base.GetDimensions().Center() - this._selectedBorderTexture.Size() / 2f, Color.White);
			}
			if (this._hovered)
			{
				spriteBatch.Draw(this._hoveredBorderTexture.Value, base.GetDimensions().Center() - this._hoveredBorderTexture.Size() / 2f, Color.White);
			}
			if (this._framesToSkip > 0)
			{
				this._framesToSkip--;
				return;
			}
			int head = this._player.head;
			this._player.head = -1;
			int hair = this._player.hair;
			this._player.hair = this.HairStyleId;
			Main.PlayerRenderer.DrawPlayerHead(Main.Camera, this._player, base.GetDimensions().Center() + value, 1f, 1f, default(Color));
			this._player.hair = hair;
			this._player.head = head;
		}

		// Token: 0x06003A7D RID: 14973 RVA: 0x00613453 File Offset: 0x00611653
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			this._player.hair = this.HairStyleId;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00613482 File Offset: 0x00611682
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00613492 File Offset: 0x00611692
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x0400695A RID: 26970
		private readonly Player _player;

		// Token: 0x0400695B RID: 26971
		public readonly int HairStyleId;

		// Token: 0x0400695C RID: 26972
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x0400695D RID: 26973
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x0400695E RID: 26974
		private bool _hovered;

		// Token: 0x0400695F RID: 26975
		private bool _soundedHover;

		// Token: 0x04006960 RID: 26976
		private int _framesToSkip;
	}
}
