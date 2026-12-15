using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000884 RID: 2180
	public class UICharacter : UIElement
	{
		// Token: 0x060043B2 RID: 17330 RVA: 0x00648FC8 File Offset: 0x006471C8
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

		// Token: 0x060043B3 RID: 17331 RVA: 0x00649090 File Offset: 0x00647290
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

		// Token: 0x060043B4 RID: 17332 RVA: 0x006490E5 File Offset: 0x006472E5
		private Projectile PreparePetProjectiles_CreatePetProjectileDummy(int projectileId)
		{
			Projectile projectile = new Projectile();
			projectile.SetDefaults(projectileId);
			projectile.isAPreviewDummy = true;
			return projectile;
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x006490FA File Offset: 0x006472FA
		public override void Update(GameTime gameTime)
		{
			if (this._animated)
			{
				this._animationCounter++;
			}
			base.Update(gameTime);
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x0064911C File Offset: 0x0064731C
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

		// Token: 0x060043B7 RID: 17335 RVA: 0x006491C4 File Offset: 0x006473C4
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

		// Token: 0x060043B8 RID: 17336 RVA: 0x006492E0 File Offset: 0x006474E0
		private Vector2 GetPlayerPosition(ref CalculatedStyle dimensions)
		{
			Vector2 result = dimensions.Position() + new Vector2(dimensions.Width * 0.5f - (float)(this._player.width >> 1), dimensions.Height * 0.5f - (float)(this._player.height >> 1));
			if (this._petProjectiles.Length != 0)
			{
				result.X -= 10f;
			}
			return result;
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x00649350 File Offset: 0x00647550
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

		// Token: 0x060043BA RID: 17338 RVA: 0x006494A5 File Offset: 0x006476A5
		public void SetAnimated(bool animated)
		{
			this._animated = animated;
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060043BB RID: 17339 RVA: 0x006494AE File Offset: 0x006476AE
		public bool IsAnimated
		{
			get
			{
				return this._animated;
			}
		}

		// Token: 0x04006ED1 RID: 28369
		private Player _player;

		// Token: 0x04006ED2 RID: 28370
		private Projectile[] _petProjectiles;

		// Token: 0x04006ED3 RID: 28371
		private Asset<Texture2D> _texture;

		// Token: 0x04006ED4 RID: 28372
		private static Item _blankItem = new Item();

		// Token: 0x04006ED5 RID: 28373
		private bool _animated;

		// Token: 0x04006ED6 RID: 28374
		private bool _drawsBackPanel;

		// Token: 0x04006ED7 RID: 28375
		private float _characterScale = 1f;

		// Token: 0x04006ED8 RID: 28376
		private int _animationCounter;

		// Token: 0x04006ED9 RID: 28377
		public Action PrepareAction;

		// Token: 0x04006EDA RID: 28378
		private static readonly Projectile[] NoPets = new Projectile[0];
	}
}
