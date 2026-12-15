using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000673 RID: 1651
	public class UIClothStyleButton : UIElement
	{
		// Token: 0x06003A2D RID: 14893 RVA: 0x00611108 File Offset: 0x0060F308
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

		// Token: 0x06003A2E RID: 14894 RVA: 0x006111D0 File Offset: 0x0060F3D0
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

		// Token: 0x06003A2F RID: 14895 RVA: 0x00611250 File Offset: 0x0060F450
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

		// Token: 0x06003A30 RID: 14896 RVA: 0x006110DF File Offset: 0x0060F2DF
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x0061136F File Offset: 0x0060F56F
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
			this._char.SetAnimated(true);
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x0061138B File Offset: 0x0060F58B
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
			this._char.SetAnimated(false);
		}

		// Token: 0x0400691A RID: 26906
		private readonly Player _player;

		// Token: 0x0400691B RID: 26907
		public readonly int ClothStyleId;

		// Token: 0x0400691C RID: 26908
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x0400691D RID: 26909
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x0400691E RID: 26910
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x0400691F RID: 26911
		private readonly UICharacter _char;

		// Token: 0x04006920 RID: 26912
		private bool _hovered;

		// Token: 0x04006921 RID: 26913
		private bool _soundedHover;

		// Token: 0x04006922 RID: 26914
		private int _realSkinVariant;

		// Token: 0x04006923 RID: 26915
		private Action PrepareAction;
	}
}
