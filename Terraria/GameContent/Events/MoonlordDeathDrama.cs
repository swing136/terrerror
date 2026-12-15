using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Utilities;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009EF RID: 2543
	public class MoonlordDeathDrama
	{
		// Token: 0x06004C4A RID: 19530 RVA: 0x006C0BE8 File Offset: 0x006BEDE8
		public static void Update(SceneState sceneState, SceneMetrics metrics)
		{
			for (int i = 0; i < MoonlordDeathDrama._pieces.Count; i++)
			{
				MoonlordDeathDrama.MoonlordPiece moonlordPiece = MoonlordDeathDrama._pieces[i];
				moonlordPiece.Update();
				if (moonlordPiece.Dead)
				{
					MoonlordDeathDrama._pieces.Remove(moonlordPiece);
					i--;
				}
			}
			for (int j = 0; j < MoonlordDeathDrama._explosions.Count; j++)
			{
				MoonlordDeathDrama.MoonlordExplosion moonlordExplosion = MoonlordDeathDrama._explosions[j];
				moonlordExplosion.Update();
				if (moonlordExplosion.Dead)
				{
					MoonlordDeathDrama._explosions.Remove(moonlordExplosion);
					j--;
				}
			}
			bool flag = false;
			for (int k = 0; k < MoonlordDeathDrama._lightSources.Count; k++)
			{
				if (metrics.Center.Distance(MoonlordDeathDrama._lightSources[k]) < 2000f)
				{
					flag = true;
					break;
				}
			}
			MoonlordDeathDrama._lightSources.Clear();
			if (!flag)
			{
				MoonlordDeathDrama.requestedLight = 0f;
			}
			sceneState.MoveTowards(ref MoonlordDeathDrama.whitening, MoonlordDeathDrama.requestedLight, 0.02f);
			MoonlordDeathDrama.requestedLight = 0f;
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x006C0CEC File Offset: 0x006BEEEC
		public static void DrawPieces(SpriteBatch spriteBatch)
		{
			Rectangle playerScreen = Utils.CenteredRectangle(Main.screenPosition + new Vector2((float)Main.screenWidth, (float)Main.screenHeight) * 0.5f, new Vector2((float)(Main.screenWidth + 1000), (float)(Main.screenHeight + 1000)));
			for (int i = 0; i < MoonlordDeathDrama._pieces.Count; i++)
			{
				if (MoonlordDeathDrama._pieces[i].InDrawRange(playerScreen))
				{
					MoonlordDeathDrama._pieces[i].Draw(spriteBatch);
				}
			}
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x006C0D7C File Offset: 0x006BEF7C
		public static void DrawExplosions(SpriteBatch spriteBatch)
		{
			Rectangle playerScreen = Utils.CenteredRectangle(Main.screenPosition + new Vector2((float)Main.screenWidth, (float)Main.screenHeight) * 0.5f, new Vector2((float)(Main.screenWidth + 1000), (float)(Main.screenHeight + 1000)));
			for (int i = 0; i < MoonlordDeathDrama._explosions.Count; i++)
			{
				if (MoonlordDeathDrama._explosions[i].InDrawRange(playerScreen))
				{
					MoonlordDeathDrama._explosions[i].Draw(spriteBatch);
				}
			}
		}

		// Token: 0x06004C4D RID: 19533 RVA: 0x006C0E0C File Offset: 0x006BF00C
		public static void DrawWhite(SpriteBatch spriteBatch)
		{
			if (MoonlordDeathDrama.whitening == 0f)
			{
				return;
			}
			Color color = Color.White * MoonlordDeathDrama.whitening;
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-2, -2, Main.screenWidth + 4, Main.screenHeight + 4), new Rectangle?(new Rectangle(0, 0, 1, 1)), color);
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x006C0E6C File Offset: 0x006BF06C
		public static void ThrowPieces(Vector2 MoonlordCoreCenter, int DramaSeed)
		{
			UnifiedRandom r = new UnifiedRandom(DramaSeed);
			Vector2 value = Vector2.UnitY.RotatedBy((double)(r.NextFloat() * 1.5707964f - 0.7853982f + 3.1415927f), default(Vector2));
			MoonlordDeathDrama._pieces.Add(new MoonlordDeathDrama.MoonlordPiece(Main.Assets.Request<Texture2D>("Images/Misc/MoonExplosion/Spine", 1).Value, new Vector2(64f, 150f), MoonlordCoreCenter + new Vector2(0f, 50f), value * 6f, 0f, r.NextFloat() * 0.1f - 0.05f));
			value = Vector2.UnitY.RotatedBy((double)(r.NextFloat() * 1.5707964f - 0.7853982f + 3.1415927f), default(Vector2));
			MoonlordDeathDrama._pieces.Add(new MoonlordDeathDrama.MoonlordPiece(Main.Assets.Request<Texture2D>("Images/Misc/MoonExplosion/Shoulder", 1).Value, new Vector2(40f, 120f), MoonlordCoreCenter + new Vector2(50f, -120f), value * 10f, 0f, r.NextFloat() * 0.1f - 0.05f));
			value = Vector2.UnitY.RotatedBy((double)(r.NextFloat() * 1.5707964f - 0.7853982f + 3.1415927f), default(Vector2));
			MoonlordDeathDrama._pieces.Add(new MoonlordDeathDrama.MoonlordPiece(Main.Assets.Request<Texture2D>("Images/Misc/MoonExplosion/Torso", 1).Value, new Vector2(192f, 252f), MoonlordCoreCenter, value * 8f, 0f, r.NextFloat() * 0.1f - 0.05f));
			value = Vector2.UnitY.RotatedBy((double)(r.NextFloat() * 1.5707964f - 0.7853982f + 3.1415927f), default(Vector2));
			MoonlordDeathDrama._pieces.Add(new MoonlordDeathDrama.MoonlordPiece(Main.Assets.Request<Texture2D>("Images/Misc/MoonExplosion/Head", 1).Value, new Vector2(138f, 185f), MoonlordCoreCenter - new Vector2(0f, 200f), value * 12f, 0f, r.NextFloat() * 0.1f - 0.05f));
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x006C10C8 File Offset: 0x006BF2C8
		public static void AddExplosion(Vector2 spot)
		{
			MoonlordDeathDrama._explosions.Add(new MoonlordDeathDrama.MoonlordExplosion(Main.Assets.Request<Texture2D>("Images/Misc/MoonExplosion/Explosion", 1).Value, spot, Main.rand.Next(2, 4)));
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x006C10FB File Offset: 0x006BF2FB
		public static void RequestLight(float light, Vector2 spot)
		{
			MoonlordDeathDrama._lightSources.Add(spot);
			if (light > 1f)
			{
				light = 1f;
			}
			if (MoonlordDeathDrama.requestedLight < light)
			{
				MoonlordDeathDrama.requestedLight = light;
			}
		}

		// Token: 0x04007512 RID: 29970
		private static List<MoonlordDeathDrama.MoonlordPiece> _pieces = new List<MoonlordDeathDrama.MoonlordPiece>();

		// Token: 0x04007513 RID: 29971
		private static List<MoonlordDeathDrama.MoonlordExplosion> _explosions = new List<MoonlordDeathDrama.MoonlordExplosion>();

		// Token: 0x04007514 RID: 29972
		private static List<Vector2> _lightSources = new List<Vector2>();

		// Token: 0x04007515 RID: 29973
		private static float whitening;

		// Token: 0x04007516 RID: 29974
		private static float requestedLight;

		// Token: 0x020009F0 RID: 2544
		public class MoonlordPiece
		{
			// Token: 0x06004C53 RID: 19539 RVA: 0x006C1145 File Offset: 0x006BF345
			public MoonlordPiece(Texture2D pieceTexture, Vector2 textureOrigin, Vector2 centerPos, Vector2 velocity, float rot, float angularVelocity)
			{
				this._texture = pieceTexture;
				this._origin = textureOrigin;
				this._position = centerPos;
				this._velocity = velocity;
				this._rotation = rot;
				this._rotationVelocity = angularVelocity;
			}

			// Token: 0x06004C54 RID: 19540 RVA: 0x006C117C File Offset: 0x006BF37C
			public void Update()
			{
				this._velocity.Y = this._velocity.Y + 0.3f;
				this._rotation += this._rotationVelocity;
				this._rotationVelocity *= 0.99f;
				this._position += this._velocity;
			}

			// Token: 0x06004C55 RID: 19541 RVA: 0x006C11DC File Offset: 0x006BF3DC
			public void Draw(SpriteBatch sp)
			{
				Color light = this.GetLight();
				sp.Draw(this._texture, this._position - Main.screenPosition, null, light, this._rotation, this._origin, 1f, SpriteEffects.None, 0f);
			}

			// Token: 0x17000561 RID: 1377
			// (get) Token: 0x06004C56 RID: 19542 RVA: 0x006C1230 File Offset: 0x006BF430
			public bool Dead
			{
				get
				{
					return this._position.Y > (float)(Main.maxTilesY * 16) - 480f || this._position.X < 480f || this._position.X >= (float)(Main.maxTilesX * 16) - 480f;
				}
			}

			// Token: 0x06004C57 RID: 19543 RVA: 0x006C128C File Offset: 0x006BF48C
			public bool InDrawRange(Rectangle playerScreen)
			{
				return playerScreen.Contains(this._position.ToPoint());
			}

			// Token: 0x06004C58 RID: 19544 RVA: 0x006C12A0 File Offset: 0x006BF4A0
			public Color GetLight()
			{
				Vector3 vector = Vector3.Zero;
				float num = 0f;
				int num2 = 5;
				Point point = this._position.ToTileCoordinates();
				for (int i = point.X - num2; i <= point.X + num2; i++)
				{
					for (int j = point.Y - num2; j <= point.Y + num2; j++)
					{
						vector += Lighting.GetColor(i, j).ToVector3();
						num += 1f;
					}
				}
				if (num == 0f)
				{
					return Color.White;
				}
				return new Color(vector / num);
			}

			// Token: 0x04007517 RID: 29975
			private Texture2D _texture;

			// Token: 0x04007518 RID: 29976
			private Vector2 _position;

			// Token: 0x04007519 RID: 29977
			private Vector2 _velocity;

			// Token: 0x0400751A RID: 29978
			private Vector2 _origin;

			// Token: 0x0400751B RID: 29979
			private float _rotation;

			// Token: 0x0400751C RID: 29980
			private float _rotationVelocity;
		}

		// Token: 0x020009F1 RID: 2545
		public class MoonlordExplosion
		{
			// Token: 0x06004C59 RID: 19545 RVA: 0x006C1340 File Offset: 0x006BF540
			public MoonlordExplosion(Texture2D pieceTexture, Vector2 centerPos, int frameSpeed)
			{
				this._texture = pieceTexture;
				this._position = centerPos;
				this._frameSpeed = frameSpeed;
				this._frameCounter = 0;
				this._frame = this._texture.Frame(1, 7, 0, 0, 0, 0);
				this._origin = this._frame.Size() / 2f;
			}

			// Token: 0x06004C5A RID: 19546 RVA: 0x006C13A1 File Offset: 0x006BF5A1
			public void Update()
			{
				this._frameCounter++;
				this._frame = this._texture.Frame(1, 7, 0, this._frameCounter / this._frameSpeed, 0, 0);
			}

			// Token: 0x06004C5B RID: 19547 RVA: 0x006C13D4 File Offset: 0x006BF5D4
			public void Draw(SpriteBatch sp)
			{
				Color light = this.GetLight();
				sp.Draw(this._texture, this._position - Main.screenPosition, new Rectangle?(this._frame), light, 0f, this._origin, 1f, SpriteEffects.None, 0f);
			}

			// Token: 0x17000562 RID: 1378
			// (get) Token: 0x06004C5C RID: 19548 RVA: 0x006C1428 File Offset: 0x006BF628
			public bool Dead
			{
				get
				{
					return this._position.Y > (float)(Main.maxTilesY * 16) - 480f || this._position.X < 480f || this._position.X >= (float)(Main.maxTilesX * 16) - 480f || this._frameCounter >= this._frameSpeed * 7;
				}
			}

			// Token: 0x06004C5D RID: 19549 RVA: 0x006C1494 File Offset: 0x006BF694
			public bool InDrawRange(Rectangle playerScreen)
			{
				return playerScreen.Contains(this._position.ToPoint());
			}

			// Token: 0x06004C5E RID: 19550 RVA: 0x006C14A8 File Offset: 0x006BF6A8
			public Color GetLight()
			{
				return new Color(255, 255, 255, 127);
			}

			// Token: 0x0400751D RID: 29981
			private Texture2D _texture;

			// Token: 0x0400751E RID: 29982
			private Vector2 _position;

			// Token: 0x0400751F RID: 29983
			private Vector2 _origin;

			// Token: 0x04007520 RID: 29984
			private Rectangle _frame;

			// Token: 0x04007521 RID: 29985
			private int _frameCounter;

			// Token: 0x04007522 RID: 29986
			private int _frameSpeed;
		}
	}
}
