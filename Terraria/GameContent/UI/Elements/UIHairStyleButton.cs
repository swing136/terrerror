using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200086E RID: 2158
	public class UIHairStyleButton : UIImageButton
	{
		// Token: 0x0600433E RID: 17214 RVA: 0x00644DC4 File Offset: 0x00642FC4
		public UIHairStyleButton(Player player, int hairStyleId) : base(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanel", 1), null)
		{
			this._player = player;
			this.HairStyleId = hairStyleId;
			this.Width = StyleDimension.FromPixels(44f);
			this.Height = StyleDimension.FromPixels(44f);
			this._selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x00644E4A File Offset: 0x0064304A
		public void SkipRenderingContent(int timeInFrames)
		{
			this._framesToSkip = timeInFrames;
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x00644E54 File Offset: 0x00643054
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

		// Token: 0x06004341 RID: 17217 RVA: 0x00644FE7 File Offset: 0x006431E7
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			this._player.hair = this.HairStyleId;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x06004342 RID: 17218 RVA: 0x00645016 File Offset: 0x00643216
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x00645026 File Offset: 0x00643226
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x04006E55 RID: 28245
		private readonly Player _player;

		// Token: 0x04006E56 RID: 28246
		public readonly int HairStyleId;

		// Token: 0x04006E57 RID: 28247
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x04006E58 RID: 28248
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006E59 RID: 28249
		private bool _hovered;

		// Token: 0x04006E5A RID: 28250
		private bool _soundedHover;

		// Token: 0x04006E5B RID: 28251
		private int _framesToSkip;
	}
}
