using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200086C RID: 2156
	public class UIClothStyleButton : UIElement
	{
		// Token: 0x06004333 RID: 17203 RVA: 0x00644898 File Offset: 0x00642A98
		public UIClothStyleButton(Player player, int clothStyleId, Action prepareAction = null)
		{
			this._player = player;
			this.ClothStyleId = clothStyleId;
			this.PrepareAction = prepareAction;
			this.Width = StyleDimension.FromPixels(44f);
			this.Height = StyleDimension.FromPixels(80f);
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanel", 1);
			this._selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
			this._char = new UICharacter(this._player, false, false, 1f, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			base.Append(this._char);
		}

		// Token: 0x06004334 RID: 17204 RVA: 0x00644960 File Offset: 0x00642B60
		public override void Draw(SpriteBatch spriteBatch)
		{
			this._realSkinVariant = this._player.skinVariant;
			this._player.skinVariant = this.ClothStyleId;
			int hair = this._player.hair;
			if (this.PrepareAction != null)
			{
				this.PrepareAction();
			}
			this._player.PlayerFrame();
			base.Draw(spriteBatch);
			this._player.skinVariant = this._realSkinVariant;
			this._player.hair = hair;
		}

		// Token: 0x06004335 RID: 17205 RVA: 0x006449E0 File Offset: 0x00642BE0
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
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.White * 0.5f);
			if (this._realSkinVariant == this.ClothStyleId)
			{
				Utils.DrawSplicedPanel(spriteBatch, this._selectedBorderTexture.Value, (int)dimensions.X + 3, (int)dimensions.Y + 3, (int)dimensions.Width - 6, (int)dimensions.Height - 6, 10, 10, 10, 10, Color.White);
			}
			if (this._hovered)
			{
				Utils.DrawSplicedPanel(spriteBatch, this._hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.White);
			}
		}

		// Token: 0x06004336 RID: 17206 RVA: 0x0064486F File Offset: 0x00642A6F
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
		}

		// Token: 0x06004337 RID: 17207 RVA: 0x00644AFF File Offset: 0x00642CFF
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
			this._char.SetAnimated(true);
		}

		// Token: 0x06004338 RID: 17208 RVA: 0x00644B1B File Offset: 0x00642D1B
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
			this._char.SetAnimated(false);
		}

		// Token: 0x04006E43 RID: 28227
		private readonly Player _player;

		// Token: 0x04006E44 RID: 28228
		public readonly int ClothStyleId;

		// Token: 0x04006E45 RID: 28229
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006E46 RID: 28230
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x04006E47 RID: 28231
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006E48 RID: 28232
		private readonly UICharacter _char;

		// Token: 0x04006E49 RID: 28233
		private bool _hovered;

		// Token: 0x04006E4A RID: 28234
		private bool _soundedHover;

		// Token: 0x04006E4B RID: 28235
		private int _realSkinVariant;

		// Token: 0x04006E4C RID: 28236
		private Action PrepareAction;
	}
}
