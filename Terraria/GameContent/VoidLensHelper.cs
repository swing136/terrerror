using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x02000586 RID: 1414
	public struct VoidLensHelper
	{
		// Token: 0x060031F3 RID: 12787 RVA: 0x005CB49D File Offset: 0x005C969D
		public VoidLensHelper(Projectile proj)
		{
			this._position = proj.Center;
			this._opacity = proj.Opacity;
			this._frameNumber = proj.frame;
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x005CB4C4 File Offset: 0x005C96C4
		public VoidLensHelper(Vector2 worldPosition, float opacity)
		{
			worldPosition.Y -= 2f;
			this._position = worldPosition;
			this._opacity = opacity;
			this._frameNumber = (int)(((float)Main.tileFrameCounter[491] + this._position.X + this._position.Y) % 40f) / 5;
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x005CB522 File Offset: 0x005C9722
		public void Update()
		{
			Lighting.AddLight(this._position, 0.4f, 0.2f, 0.9f);
			this.SpawnVoidLensDust();
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x005CB544 File Offset: 0x005C9744
		public void SpawnVoidLensDust()
		{
			if (Main.rand.Next(3) == 0)
			{
				if (Main.rand.Next(2) == 0)
				{
					Vector2 vector = Vector2.UnitY.RotatedByRandom(6.2831854820251465);
					vector *= new Vector2(0.5f, 1f);
					Dust dust = Dust.NewDustDirect(this._position - vector * 30f, 0, 0, Utils.SelectRandom<int>(Main.rand, new int[]
					{
						86,
						88
					}), 0f, 0f, 0, default(Color), 1f);
					dust.noGravity = true;
					dust.noLightEmittance = true;
					dust.position = this._position - vector.SafeNormalize(Vector2.Zero) * (float)Main.rand.Next(10, 21);
					dust.velocity = vector.RotatedBy(1.5707963705062866, default(Vector2)) * 2f;
					dust.scale = 0.5f + Main.rand.NextFloat();
					dust.fadeIn = 0.5f;
					dust.customData = this;
					dust.position += dust.velocity * 10f;
					dust.velocity *= -1f;
					return;
				}
				Vector2 vector2 = Vector2.UnitY.RotatedByRandom(6.2831854820251465);
				vector2 *= new Vector2(0.5f, 1f);
				Dust dust2 = Dust.NewDustDirect(this._position - vector2 * 30f, 0, 0, Utils.SelectRandom<int>(Main.rand, new int[]
				{
					86,
					88
				}), 0f, 0f, 0, default(Color), 1f);
				dust2.noGravity = true;
				dust2.noLightEmittance = true;
				dust2.position = this._position - vector2.SafeNormalize(Vector2.Zero) * (float)Main.rand.Next(5, 10);
				dust2.velocity = vector2.RotatedBy(-1.5707963705062866, default(Vector2)) * 3f;
				dust2.scale = 0.5f + Main.rand.NextFloat();
				dust2.fadeIn = 0.5f;
				dust2.customData = this;
				dust2.position += dust2.velocity * 10f;
				dust2.velocity *= -1f;
			}
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x005CB818 File Offset: 0x005C9A18
		public void DrawToDrawData(List<DrawData> drawDataList, int selectionMode)
		{
			Main.instance.LoadProjectile(734);
			Asset<Texture2D> asset = TextureAssets.Projectile[734];
			Rectangle rectangle = asset.Frame(1, 8, 0, this._frameNumber, 0, 0);
			Color color = Lighting.GetColor(this._position.ToTileCoordinates());
			color = Color.Lerp(color, Color.White, 0.5f);
			color *= this._opacity;
			DrawData drawData = new DrawData(asset.Value, this._position - Main.screenPosition, new Rectangle?(rectangle), color, 0f, rectangle.Size() / 2f, 1f, SpriteEffects.None, 0f);
			drawDataList.Add(drawData);
			for (float num = 0f; num < 1f; num += 0.34f)
			{
				DrawData item = drawData;
				item.color = new Color(127, 50, 127, 0) * this._opacity;
				item.scale *= 1.1f;
				float x = (Main.GlobalTimeWrappedHourly / 5f * 6.2831855f).ToRotationVector2().X;
				item.color *= x * 0.1f + 0.3f;
				item.position += ((Main.GlobalTimeWrappedHourly / 5f + num) * 6.2831855f).ToRotationVector2() * (x * 1f + 2f);
				drawDataList.Add(item);
			}
			if (selectionMode != 0)
			{
				int num2 = (int)((color.R + color.G + color.B) / 3);
				if (num2 > 10)
				{
					Color selectionGlowColor = Colors.GetSelectionGlowColor(selectionMode == 2, num2);
					drawData = new DrawData(TextureAssets.Extra[93].Value, this._position - Main.screenPosition, new Rectangle?(rectangle), selectionGlowColor, 0f, rectangle.Size() / 2f, 1f, SpriteEffects.None, 0f);
					drawDataList.Add(drawData);
				}
			}
		}

		// Token: 0x04006181 RID: 24961
		private readonly Vector2 _position;

		// Token: 0x04006182 RID: 24962
		private readonly float _opacity;

		// Token: 0x04006183 RID: 24963
		private readonly int _frameNumber;
	}
}
