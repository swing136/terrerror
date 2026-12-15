using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006A4 RID: 1700
	public class UICharacter : UIElement
	{
		// Token: 0x06003B71 RID: 15217 RVA: 0x0061A788 File Offset: 0x00618988
		public UICharacter(Player player, bool animated = false, bool hasBackPanel = true, float characterScale = 1f, bool useAClone = false)
		{
			this._player = player;
			if (useAClone)
			{
				this._player = player.SerializedClone();
				this._player.dead = false;
				this._player.PlayerFrame();
			}
			this.Width.Set(59f, 0f);
			this.Height.Set(58f, 0f);
			this._texture = Main.Assets.Request<Texture2D>("Images/UI/PlayerBackground", 1);
			this.UseImmediateMode = true;
			this._animated = animated;
			this._drawsBackPanel = hasBackPanel;
			this._characterScale = characterScale;
			this.OverrideSamplerState = SamplerState.PointClamp;
			this._petProjectiles = UICharacter.NoPets;
			this.PreparePetProjectiles();
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x0061A850 File Offset: 0x00618A50
		private void PreparePetProjectiles()
		{
			if (this._player.hideMisc[0])
			{
				return;
			}
			Item item = this._player.miscEquips[0];
			if (item.IsAir)
			{
				return;
			}
			int shoot = item.shoot;
			this._petProjectiles = new Projectile[]
			{
				this.PreparePetProjectiles_CreatePetProjectileDummy(shoot)
			};
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x0061A8A5 File Offset: 0x00618AA5
		private Projectile PreparePetProjectiles_CreatePetProjectileDummy(int projectileId)
		{
			Projectile projectile = new Projectile();
			projectile.SetDefaults(projectileId);
			projectile.isAPreviewDummy = true;
			return projectile;
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x0061A8BA File Offset: 0x00618ABA
		public override void Update(GameTime gameTime)
		{
			if (this._animated)
			{
				this._animationCounter++;
			}
			base.Update(gameTime);
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x0061A8DC File Offset: 0x00618ADC
		private void UpdateAnim()
		{
			if (!this._animated)
			{
				this._player.bodyFrame.Y = (this._player.legFrame.Y = (this._player.headFrame.Y = 0));
				return;
			}
			int num = (int)(Main.GlobalTimeWrappedHourly / 0.07f) % 14 + 6;
			this._player.bodyFrame.Y = (this._player.legFrame.Y = (this._player.headFrame.Y = num * 56));
			this._player.WingFrame(false);
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x0061A984 File Offset: 0x00618B84
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			if (this._drawsBackPanel)
			{
				spriteBatch.Draw(this._texture.Value, dimensions.Position(), Color.White);
			}
			this._player.ResetEffects();
			this._player.ResetVisibleAccessories();
			this._player.UpdateMiscCounter();
			this._player.UpdateDyes();
			if (this.PrepareAction != null)
			{
				this.PrepareAction();
			}
			this._player.PlayerFrame();
			this.UpdateAnim();
			this.DrawPets(spriteBatch);
			Vector2 playerPosition = this.GetPlayerPosition(ref dimensions);
			Item item = this._player.inventory[this._player.selectedItem];
			this._player.inventory[this._player.selectedItem] = UICharacter._blankItem;
			Main.PlayerRenderer.DrawPlayer(Main.Camera, this._player, playerPosition + Main.screenPosition, 0f, Vector2.Zero, 0f, this._characterScale);
			this._player.inventory[this._player.selectedItem] = item;
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x0061AAA0 File Offset: 0x00618CA0
		private Vector2 GetPlayerPosition(ref CalculatedStyle dimensions)
		{
			Vector2 result = dimensions.Position() + new Vector2(dimensions.Width * 0.5f - (float)(this._player.width >> 1), dimensions.Height * 0.5f - (float)(this._player.height >> 1));
			if (this._petProjectiles.Length != 0)
			{
				result.X -= 10f;
			}
			return result;
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x0061AB10 File Offset: 0x00618D10
		public void DrawPets(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Vector2 playerPosition = this.GetPlayerPosition(ref dimensions);
			for (int i = 0; i < this._petProjectiles.Length; i++)
			{
				Projectile projectile = this._petProjectiles[i];
				Vector2 value = playerPosition + new Vector2(0f, (float)this._player.height) + new Vector2(20f, 0f) + new Vector2(0f, (float)(-(float)projectile.height));
				projectile.position = value + Main.screenPosition;
				projectile.velocity = new Vector2(0.1f, 0f);
				projectile.direction = 1;
				projectile.owner = Main.myPlayer;
				ProjectileID.Sets.CharacterPreviewAnimations[projectile.type].ApplyTo(projectile, this._animated);
				Player player = Main.player[Main.myPlayer];
				Main.player[Main.myPlayer] = this._player;
				Main.instance.DrawProjDirect(projectile, null);
				Main.player[Main.myPlayer] = player;
			}
			spriteBatch.End();
			spriteBatch.Begin(SpriteSortMode.Immediate, spriteBatch.GraphicsDevice.BlendState, spriteBatch.GraphicsDevice.SamplerStates[0], spriteBatch.GraphicsDevice.DepthStencilState, spriteBatch.GraphicsDevice.RasterizerState, null, Main.UIScaleMatrix);
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x0061AC65 File Offset: 0x00618E65
		public void SetAnimated(bool animated)
		{
			this._animated = animated;
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x0061AC6E File Offset: 0x00618E6E
		public bool IsAnimated
		{
			get
			{
				return this._animated;
			}
		}

		// Token: 0x04006A41 RID: 27201
		private Player _player;

		// Token: 0x04006A42 RID: 27202
		private Projectile[] _petProjectiles;

		// Token: 0x04006A43 RID: 27203
		private Asset<Texture2D> _texture;

		// Token: 0x04006A44 RID: 27204
		private static Item _blankItem = new Item();

		// Token: 0x04006A45 RID: 27205
		private bool _animated;

		// Token: 0x04006A46 RID: 27206
		private bool _drawsBackPanel;

		// Token: 0x04006A47 RID: 27207
		private float _characterScale = 1f;

		// Token: 0x04006A48 RID: 27208
		private int _animationCounter;

		// Token: 0x04006A49 RID: 27209
		public Action PrepareAction;

		// Token: 0x04006A4A RID: 27210
		private static readonly Projectile[] NoPets = new Projectile[0];
	}
}
