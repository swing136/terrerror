using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.Liquid
{
	// Token: 0x0200059C RID: 1436
	public class LiquidRenderer
	{
		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060032AF RID: 12975 RVA: 0x005CF3EC File Offset: 0x005CD5EC
		// (remove) Token: 0x060032B0 RID: 12976 RVA: 0x005CF424 File Offset: 0x005CD624
		public event Action<Color[], Rectangle> WaveFilters;

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x004F2B1A File Offset: 0x004F0D1A
		private static Tile[,] Tiles
		{
			get
			{
				return Main.tile;
			}
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x005CF459 File Offset: 0x005CD659
		public static void LoadContent()
		{
			LiquidRenderer.Instance = new LiquidRenderer();
			LiquidRenderer.Instance.PrepareAssets();
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x005CF4DC File Offset: 0x005CD6DC
		private void PrepareAssets()
		{
			if (Main.dedServ)
			{
				return;
			}
			for (int i = 0; i < this._liquidTextures.Length; i++)
			{
				this._liquidTextures[i] = Main.Assets.Request<Texture2D>("Images/Misc/water_" + i, 1);
			}
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x005CF528 File Offset: 0x005CD728
		private unsafe void InternalPrepareDraw(Rectangle drawArea)
		{
			Rectangle rectangle = new Rectangle(drawArea.X - 2, drawArea.Y - 2, drawArea.Width + 4, drawArea.Height + 4);
			this._drawArea = drawArea;
			if (this._cache.Length < rectangle.Width * rectangle.Height + 1)
			{
				this._cache = new LiquidRenderer.LiquidCache[rectangle.Width * rectangle.Height + 1];
			}
			if (this._drawCache.Length < drawArea.Width * drawArea.Height + 1)
			{
				this._drawCache = new LiquidRenderer.LiquidDrawCache[drawArea.Width * drawArea.Height + 1];
			}
			if (this._drawCacheForShimmer.Length < drawArea.Width * drawArea.Height + 1)
			{
				this._drawCacheForShimmer = new LiquidRenderer.SpecialLiquidDrawCache[drawArea.Width * drawArea.Height + 1];
			}
			if (this._waveMask.Length < drawArea.Width * drawArea.Height)
			{
				this._waveMask = new Color[drawArea.Width * drawArea.Height];
			}
			fixed (LiquidRenderer.LiquidCache* ptr = &this._cache[1])
			{
				LiquidRenderer.LiquidCache* ptr2 = ptr;
				int num = rectangle.Height * 2 + 2;
				LiquidRenderer.LiquidCache* ptr3 = ptr2;
				for (int i = rectangle.X; i < rectangle.X + rectangle.Width; i++)
				{
					for (int j = rectangle.Y; j < rectangle.Y + rectangle.Height; j++)
					{
						Tile tile = LiquidRenderer.Tiles[i, j];
						if (tile == null)
						{
							tile = new Tile();
						}
						ptr3->LiquidLevel = (float)tile.liquid / 255f;
						ptr3->IsHalfBrick = (tile.halfBrick() && ptr3[-1].HasLiquid && !TileID.Sets.Platforms[(int)tile.type]);
						ptr3->IsSolid = WorldGen.SolidOrSlopedTile(tile, false);
						ptr3->HasLiquid = (tile.liquid > 0);
						ptr3->VisibleLiquidLevel = 0f;
						ptr3->HasVisibleLiquid = false;
						ptr3->HasWall = (tile.wall > 0);
						ptr3->Type = tile.liquidType();
						if (ptr3->IsHalfBrick && !ptr3->HasLiquid)
						{
							ptr3->Type = ptr3[-1].Type;
						}
						ptr3++;
					}
				}
				ptr3 = ptr2;
				ptr3 += num;
				for (int k = 2; k < rectangle.Width - 2; k++)
				{
					for (int l = 2; l < rectangle.Height - 2; l++)
					{
						float num2 = 0f;
						if (ptr3->IsHalfBrick && ptr3[-1].HasLiquid)
						{
							num2 = 1f;
						}
						else if (!ptr3->HasLiquid)
						{
							LiquidRenderer.LiquidCache liquidCache = ptr3[-1];
							LiquidRenderer.LiquidCache liquidCache2 = ptr3[1];
							LiquidRenderer.LiquidCache liquidCache3 = ptr3[-rectangle.Height];
							LiquidRenderer.LiquidCache liquidCache4 = ptr3[rectangle.Height];
							if (liquidCache.HasLiquid && liquidCache2.HasLiquid && liquidCache.Type == liquidCache2.Type && !liquidCache.IsSolid && !liquidCache2.IsSolid)
							{
								num2 = liquidCache.LiquidLevel + liquidCache2.LiquidLevel;
								ptr3->Type = liquidCache.Type;
							}
							if (liquidCache3.HasLiquid && liquidCache4.HasLiquid && liquidCache3.Type == liquidCache4.Type && !liquidCache3.IsSolid && !liquidCache4.IsSolid)
							{
								num2 = Math.Max(num2, liquidCache3.LiquidLevel + liquidCache4.LiquidLevel);
								ptr3->Type = liquidCache3.Type;
							}
							num2 *= 0.5f;
						}
						else
						{
							num2 = ptr3->LiquidLevel;
						}
						ptr3->VisibleLiquidLevel = num2;
						ptr3->HasVisibleLiquid = (num2 != 0f);
						ptr3++;
					}
					ptr3 += 4;
				}
				ptr3 = ptr2;
				for (int m = 0; m < rectangle.Width; m++)
				{
					for (int n = 0; n < rectangle.Height; n++)
					{
						if (ptr3->HasVisibleLiquid && (!ptr3->IsSolid || ptr3->IsHalfBrick))
						{
							ptr3->Opacity = 1f;
							ptr3->VisibleType = ptr3->Type;
							float num3 = 1f / (float)(LiquidRenderer.WATERFALL_LENGTH[(int)ptr3->Type] + 1);
							float num4 = 1f;
							int num5 = Math.Min(rectangle.Height - n, LiquidRenderer.WATERFALL_LENGTH[(int)ptr3->Type] + 1);
							for (int num6 = 1; num6 < num5; num6++)
							{
								num4 -= num3;
								if (ptr3[num6].IsSolid)
								{
									break;
								}
								ptr3[num6].VisibleLiquidLevel = Math.Max(ptr3[num6].VisibleLiquidLevel, ptr3->VisibleLiquidLevel * num4);
								ptr3[num6].Opacity = num4;
								ptr3[num6].VisibleType = ptr3->Type;
							}
						}
						if (ptr3->IsSolid && !ptr3->IsHalfBrick)
						{
							ptr3->VisibleLiquidLevel = 1f;
							ptr3->HasVisibleLiquid = false;
						}
						else
						{
							ptr3->HasVisibleLiquid = (ptr3->VisibleLiquidLevel != 0f);
						}
						ptr3++;
					}
				}
				ptr3 = ptr2;
				ptr3 += num;
				for (int num7 = 2; num7 < rectangle.Width - 2; num7++)
				{
					for (int num8 = 2; num8 < rectangle.Height - 2; num8++)
					{
						if (!ptr3->HasVisibleLiquid)
						{
							ptr3->HasLeftEdge = false;
							ptr3->HasTopEdge = false;
							ptr3->HasRightEdge = false;
							ptr3->HasBottomEdge = false;
						}
						else
						{
							LiquidRenderer.LiquidCache liquidCache = ptr3[-1];
							LiquidRenderer.LiquidCache liquidCache2 = ptr3[1];
							LiquidRenderer.LiquidCache liquidCache3 = ptr3[-rectangle.Height];
							LiquidRenderer.LiquidCache liquidCache4 = ptr3[rectangle.Height];
							float num9 = 0f;
							float num10 = 1f;
							float num11 = 0f;
							float num12 = 1f;
							float visibleLiquidLevel = ptr3->VisibleLiquidLevel;
							if (!liquidCache.HasVisibleLiquid)
							{
								num11 += liquidCache2.VisibleLiquidLevel * (1f - visibleLiquidLevel);
							}
							if (!liquidCache2.HasVisibleLiquid && !liquidCache2.IsSolid && !liquidCache2.IsHalfBrick)
							{
								num12 -= liquidCache.VisibleLiquidLevel * (1f - visibleLiquidLevel);
							}
							if (!liquidCache3.HasVisibleLiquid && !liquidCache3.IsSolid && !liquidCache3.IsHalfBrick)
							{
								num9 += liquidCache4.VisibleLiquidLevel * (1f - visibleLiquidLevel);
							}
							if (!liquidCache4.HasVisibleLiquid && !liquidCache4.IsSolid && !liquidCache4.IsHalfBrick)
							{
								num10 -= liquidCache3.VisibleLiquidLevel * (1f - visibleLiquidLevel);
							}
							ptr3->LeftWall = num9;
							ptr3->RightWall = num10;
							ptr3->BottomWall = num12;
							ptr3->TopWall = num11;
							Point zero = Point.Zero;
							ptr3->HasTopEdge = ((!liquidCache.HasVisibleLiquid && !liquidCache.IsSolid) || num11 != 0f);
							ptr3->HasBottomEdge = ((!liquidCache2.HasVisibleLiquid && !liquidCache2.IsSolid) || num12 != 1f);
							ptr3->HasLeftEdge = ((!liquidCache3.HasVisibleLiquid && !liquidCache3.IsSolid) || num9 != 0f);
							ptr3->HasRightEdge = ((!liquidCache4.HasVisibleLiquid && !liquidCache4.IsSolid) || num10 != 1f);
							if (!ptr3->HasLeftEdge)
							{
								if (ptr3->HasRightEdge)
								{
									zero.X += 32;
								}
								else
								{
									zero.X += 16;
								}
							}
							if (ptr3->HasLeftEdge && ptr3->HasRightEdge)
							{
								zero.X = 16;
								zero.Y += 32;
								if (ptr3->HasTopEdge)
								{
									zero.Y = 16;
								}
							}
							else if (!ptr3->HasTopEdge)
							{
								if (!ptr3->HasLeftEdge && !ptr3->HasRightEdge)
								{
									zero.Y += 48;
								}
								else
								{
									zero.Y += 16;
								}
							}
							if (zero.Y == 16 && (ptr3->HasLeftEdge ^ ptr3->HasRightEdge) && (num8 + rectangle.Y) % 2 == 0)
							{
								zero.Y += 16;
							}
							ptr3->FrameOffset = zero;
						}
						ptr3++;
					}
					ptr3 += 4;
				}
				ptr3 = ptr2;
				ptr3 += num;
				for (int num13 = 2; num13 < rectangle.Width - 2; num13++)
				{
					for (int num14 = 2; num14 < rectangle.Height - 2; num14++)
					{
						if (ptr3->HasVisibleLiquid)
						{
							LiquidRenderer.LiquidCache liquidCache = ptr3[-1];
							LiquidRenderer.LiquidCache liquidCache2 = ptr3[1];
							LiquidRenderer.LiquidCache liquidCache3 = ptr3[-rectangle.Height];
							LiquidRenderer.LiquidCache liquidCache4 = ptr3[rectangle.Height];
							ptr3->VisibleLeftWall = ptr3->LeftWall;
							ptr3->VisibleRightWall = ptr3->RightWall;
							ptr3->VisibleTopWall = ptr3->TopWall;
							ptr3->VisibleBottomWall = ptr3->BottomWall;
							if (liquidCache.HasVisibleLiquid && liquidCache2.HasVisibleLiquid)
							{
								if (ptr3->HasLeftEdge)
								{
									ptr3->VisibleLeftWall = (ptr3->LeftWall * 2f + liquidCache.LeftWall + liquidCache2.LeftWall) * 0.25f;
								}
								if (ptr3->HasRightEdge)
								{
									ptr3->VisibleRightWall = (ptr3->RightWall * 2f + liquidCache.RightWall + liquidCache2.RightWall) * 0.25f;
								}
							}
							if (liquidCache3.HasVisibleLiquid && liquidCache4.HasVisibleLiquid)
							{
								if (ptr3->HasTopEdge)
								{
									ptr3->VisibleTopWall = (ptr3->TopWall * 2f + liquidCache3.TopWall + liquidCache4.TopWall) * 0.25f;
								}
								if (ptr3->HasBottomEdge)
								{
									ptr3->VisibleBottomWall = (ptr3->BottomWall * 2f + liquidCache3.BottomWall + liquidCache4.BottomWall) * 0.25f;
								}
							}
						}
						ptr3++;
					}
					ptr3 += 4;
				}
				ptr3 = ptr2;
				ptr3 += num;
				for (int num15 = 2; num15 < rectangle.Width - 2; num15++)
				{
					for (int num16 = 2; num16 < rectangle.Height - 2; num16++)
					{
						if (ptr3->HasLiquid)
						{
							LiquidRenderer.LiquidCache liquidCache = ptr3[-1];
							LiquidRenderer.LiquidCache liquidCache2 = ptr3[1];
							LiquidRenderer.LiquidCache liquidCache3 = ptr3[-rectangle.Height];
							LiquidRenderer.LiquidCache liquidCache4 = ptr3[rectangle.Height];
							if (ptr3->HasTopEdge && !ptr3->HasBottomEdge && (ptr3->HasLeftEdge ^ ptr3->HasRightEdge))
							{
								if (ptr3->HasRightEdge)
								{
									ptr3->VisibleRightWall = liquidCache2.VisibleRightWall;
									ptr3->VisibleTopWall = liquidCache3.VisibleTopWall;
								}
								else
								{
									ptr3->VisibleLeftWall = liquidCache2.VisibleLeftWall;
									ptr3->VisibleTopWall = liquidCache4.VisibleTopWall;
								}
							}
							else if (liquidCache2.FrameOffset.X == 16 && liquidCache2.FrameOffset.Y == 32)
							{
								if (ptr3->VisibleLeftWall > 0.5f)
								{
									ptr3->VisibleLeftWall = 0f;
									ptr3->FrameOffset = new Point(0, 0);
								}
								else if (ptr3->VisibleRightWall < 0.5f)
								{
									ptr3->VisibleRightWall = 1f;
									ptr3->FrameOffset = new Point(32, 0);
								}
							}
						}
						ptr3++;
					}
					ptr3 += 4;
				}
				ptr3 = ptr2;
				ptr3 += num;
				for (int num17 = 2; num17 < rectangle.Width - 2; num17++)
				{
					for (int num18 = 2; num18 < rectangle.Height - 2; num18++)
					{
						if (ptr3->HasLiquid)
						{
							LiquidRenderer.LiquidCache liquidCache = ptr3[-1];
							LiquidRenderer.LiquidCache liquidCache2 = ptr3[1];
							LiquidRenderer.LiquidCache liquidCache3 = ptr3[-rectangle.Height];
							LiquidRenderer.LiquidCache liquidCache4 = ptr3[rectangle.Height];
							if (!ptr3->HasBottomEdge && !ptr3->HasLeftEdge && !ptr3->HasTopEdge && !ptr3->HasRightEdge)
							{
								if (liquidCache3.HasTopEdge && liquidCache.HasLeftEdge)
								{
									ptr3->FrameOffset.X = Math.Max(4, (int)(16f - liquidCache.VisibleLeftWall * 16f)) - 4;
									ptr3->FrameOffset.Y = 48 + Math.Max(4, (int)(16f - liquidCache3.VisibleTopWall * 16f)) - 4;
									ptr3->VisibleLeftWall = 0f;
									ptr3->VisibleTopWall = 0f;
									ptr3->VisibleRightWall = 1f;
									ptr3->VisibleBottomWall = 1f;
								}
								else if (liquidCache4.HasTopEdge && liquidCache.HasRightEdge)
								{
									ptr3->FrameOffset.X = 32 - Math.Min(16, (int)(liquidCache.VisibleRightWall * 16f) - 4);
									ptr3->FrameOffset.Y = 48 + Math.Max(4, (int)(16f - liquidCache4.VisibleTopWall * 16f)) - 4;
									ptr3->VisibleLeftWall = 0f;
									ptr3->VisibleTopWall = 0f;
									ptr3->VisibleRightWall = 1f;
									ptr3->VisibleBottomWall = 1f;
								}
							}
						}
						ptr3++;
					}
					ptr3 += 4;
				}
				ptr3 = ptr2;
				ptr3 += num;
				fixed (LiquidRenderer.LiquidDrawCache* ptr4 = &this._drawCache[0])
				{
					LiquidRenderer.LiquidDrawCache* ptr5 = ptr4;
					fixed (Color* ptr6 = &this._waveMask[0])
					{
						Color* ptr7 = ptr6;
						LiquidRenderer.LiquidDrawCache* ptr8 = ptr5;
						Color* ptr9 = ptr7;
						for (int num19 = 2; num19 < rectangle.Width - 2; num19++)
						{
							for (int num20 = 2; num20 < rectangle.Height - 2; num20++)
							{
								if (ptr3->HasVisibleLiquid)
								{
									float num21 = Math.Min(0.75f, ptr3->VisibleLeftWall);
									float num22 = Math.Max(0.25f, ptr3->VisibleRightWall);
									float num23 = Math.Min(0.75f, ptr3->VisibleTopWall);
									float num24 = Math.Max(0.25f, ptr3->VisibleBottomWall);
									if (ptr3->IsHalfBrick && ptr3->IsSolid && num24 > 0.5f)
									{
										num24 = 0.5f;
									}
									ptr8->IsVisible = (ptr3->HasWall || !ptr3->IsHalfBrick || !ptr3->HasLiquid || ptr3->LiquidLevel >= 1f);
									ptr8->SourceRectangle = new Rectangle((int)(16f - num22 * 16f) + ptr3->FrameOffset.X, (int)(16f - num24 * 16f) + ptr3->FrameOffset.Y, (int)Math.Ceiling((double)((num22 - num21) * 16f)), (int)Math.Ceiling((double)((num24 - num23) * 16f)));
									ptr8->IsSurfaceLiquid = (ptr3->FrameOffset.X == 16 && ptr3->FrameOffset.Y == 0 && (double)(num20 + rectangle.Y) > Main.worldSurface - 40.0);
									ptr8->Opacity = ptr3->Opacity;
									ptr8->LiquidOffset = new Vector2((float)Math.Floor((double)(num21 * 16f)), (float)Math.Floor((double)(num23 * 16f)));
									ptr8->Type = ptr3->VisibleType;
									ptr8->HasWall = ptr3->HasWall;
									byte b = LiquidRenderer.WAVE_MASK_STRENGTH[(int)ptr3->VisibleType];
									byte b2 = (byte)(b >> 1);
									ptr9->R = b2;
									ptr9->G = b2;
									ptr9->B = LiquidRenderer.VISCOSITY_MASK[(int)ptr3->VisibleType];
									ptr9->A = b;
									LiquidRenderer.LiquidCache* ptr10 = ptr3 - 1;
									if (num20 != 2 && !ptr10->HasVisibleLiquid && !ptr10->IsSolid && !ptr10->IsHalfBrick)
									{
										*(ptr9 - 1) = *ptr9;
									}
								}
								else
								{
									ptr8->IsVisible = false;
									int num25 = (!ptr3->IsSolid && !ptr3->IsHalfBrick) ? 4 : 3;
									byte b3 = LiquidRenderer.WAVE_MASK_STRENGTH[num25];
									byte b4 = (byte)(b3 >> 1);
									ptr9->R = b4;
									ptr9->G = b4;
									ptr9->B = LiquidRenderer.VISCOSITY_MASK[num25];
									ptr9->A = b3;
								}
								ptr3++;
								ptr8++;
								ptr9++;
							}
							ptr3 += 4;
						}
					}
				}
				ptr3 = ptr2;
				for (int num26 = rectangle.X; num26 < rectangle.X + rectangle.Width; num26++)
				{
					for (int num27 = rectangle.Y; num27 < rectangle.Y + rectangle.Height; num27++)
					{
						if (ptr3->VisibleType == 1 && ptr3->HasVisibleLiquid && Dust.lavaBubbles < 200 && FocusHelper.AllowMiscDustEffects)
						{
							if (this._random.Next(700) == 0)
							{
								Dust.NewDust(new Vector2((float)(num26 * 16), (float)(num27 * 16)), 16, 16, 35, 0f, 0f, 0, Color.White, 1f);
							}
							if (this._random.Next(350) == 0)
							{
								int num28 = Dust.NewDust(new Vector2((float)(num26 * 16), (float)(num27 * 16)), 16, 8, 35, 0f, 0f, 50, Color.White, 1.5f);
								Main.dust[num28].velocity *= 0.8f;
								Dust dust = Main.dust[num28];
								dust.velocity.X = dust.velocity.X * 2f;
								Dust dust2 = Main.dust[num28];
								dust2.velocity.Y = dust2.velocity.Y - (float)this._random.Next(1, 7) * 0.1f;
								if (this._random.Next(10) == 0)
								{
									Dust dust3 = Main.dust[num28];
									dust3.velocity.Y = dust3.velocity.Y * (float)this._random.Next(2, 5);
								}
								Main.dust[num28].noGravity = true;
							}
						}
						ptr3++;
					}
				}
				fixed (LiquidRenderer.LiquidDrawCache* ptr4 = &this._drawCache[0])
				{
					LiquidRenderer.LiquidDrawCache* ptr11 = ptr4;
					fixed (LiquidRenderer.SpecialLiquidDrawCache* ptr12 = &this._drawCacheForShimmer[0])
					{
						LiquidRenderer.SpecialLiquidDrawCache* ptr13 = ptr12;
						LiquidRenderer.LiquidDrawCache* ptr14 = ptr11;
						LiquidRenderer.SpecialLiquidDrawCache* ptr15 = ptr13;
						for (int num29 = 2; num29 < rectangle.Width - 2; num29++)
						{
							for (int num30 = 2; num30 < rectangle.Height - 2; num30++)
							{
								if (ptr14->IsVisible && ptr14->Type == 3)
								{
									ptr15->X = num29;
									ptr15->Y = num30;
									ptr15->IsVisible = ptr14->IsVisible;
									ptr15->HasWall = ptr14->HasWall;
									ptr15->IsSurfaceLiquid = ptr14->IsSurfaceLiquid;
									ptr15->LiquidOffset = ptr14->LiquidOffset;
									ptr15->Opacity = ptr14->Opacity;
									ptr15->SourceRectangle = ptr14->SourceRectangle;
									ptr15->Type = ptr14->Type;
									ptr14->IsVisible = false;
									ptr15++;
								}
								ptr14++;
							}
						}
						ptr15->IsVisible = false;
					}
				}
			}
			if (this.WaveFilters != null)
			{
				this.WaveFilters(this._waveMask, this.GetCachedDrawArea());
			}
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x005D0A54 File Offset: 0x005CEC54
		public unsafe void DrawNormalLiquids(SpriteBatch spriteBatch, Vector2 drawOffset, int waterStyle, float globalAlpha, bool isBackgroundDraw, bool waterOnly)
		{
			Rectangle drawArea = this._drawArea;
			Main.tileBatch.Restart();
			fixed (LiquidRenderer.LiquidDrawCache* ptr = &this._drawCache[0])
			{
				LiquidRenderer.LiquidDrawCache* ptr2 = ptr;
				for (int i = drawArea.X; i < drawArea.X + drawArea.Width; i++)
				{
					for (int j = drawArea.Y; j < drawArea.Y + drawArea.Height; j++)
					{
						if (ptr2->IsVisible && (!waterOnly || ptr2->Type == 0))
						{
							Main.tileBatch.SetLayer(0U, 0);
							Rectangle sourceRectangle = ptr2->SourceRectangle;
							if (ptr2->IsSurfaceLiquid)
							{
								sourceRectangle.Y = 1280;
							}
							else if (sourceRectangle.X == 16)
							{
								sourceRectangle.Y += this._waterfallAnimationFrame * 80;
							}
							else
							{
								sourceRectangle.Y += this._animationFrame * 80;
							}
							Vector2 liquidOffset = ptr2->LiquidOffset;
							float num = ptr2->Opacity * (isBackgroundDraw ? 1f : LiquidRenderer.DEFAULT_OPACITY[(int)ptr2->Type]);
							int num2 = (int)ptr2->Type;
							if (num2 == 0)
							{
								num2 = waterStyle;
								num *= globalAlpha;
							}
							else if (num2 == 1)
							{
								num *= Main.player[Main.myPlayer].lavaOpacity;
							}
							else if (num2 == 2)
							{
								num2 = 11;
							}
							num = Math.Min(1f, num);
							VertexColors colors;
							Lighting.GetCornerColors(i, j, out colors, 1f);
							colors.BottomLeftColor *= num;
							colors.BottomRightColor *= num;
							colors.TopLeftColor *= num;
							colors.TopRightColor *= num;
							Main.DrawTileInWater(drawOffset, i, j);
							Main.tileBatch.Draw(this._liquidTextures[num2].Value, new Vector2((float)(i << 4), (float)(j << 4)) + drawOffset + liquidOffset, sourceRectangle, colors, Vector2.Zero, 1f, SpriteEffects.None);
						}
						ptr2++;
					}
				}
			}
			int value = Main.tileBatch.End();
			(isBackgroundDraw ? TimeLogger.LiquidBackgroundDrawCalls : TimeLogger.LiquidDrawCalls).Add(value);
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x005D0CB8 File Offset: 0x005CEEB8
		public unsafe void DrawShimmer(SpriteBatch spriteBatch, Vector2 drawOffset, bool isBackgroundDraw)
		{
			Rectangle drawArea = this._drawArea;
			Main.tileBatch.Restart();
			fixed (LiquidRenderer.SpecialLiquidDrawCache* ptr = &this._drawCacheForShimmer[0])
			{
				LiquidRenderer.SpecialLiquidDrawCache* ptr2 = ptr;
				int num = this._drawCacheForShimmer.Length;
				int num2 = 0;
				while (num2 < num && ptr2->IsVisible)
				{
					Main.tileBatch.SetLayer(0U, 0);
					Rectangle sourceRectangle = ptr2->SourceRectangle;
					if (ptr2->IsSurfaceLiquid)
					{
						sourceRectangle.Y = 1280;
					}
					else
					{
						sourceRectangle.Y += this._animationFrame * 80;
					}
					Vector2 liquidOffset = ptr2->LiquidOffset;
					float num3 = ptr2->Opacity * (isBackgroundDraw ? 1f : 0.75f);
					int num4 = 14;
					num3 = Math.Min(1f, num3);
					int num5 = ptr2->X + drawArea.X - 2;
					int num6 = ptr2->Y + drawArea.Y - 2;
					VertexColors colors;
					Lighting.GetCornerColors(num5, num6, out colors, 1f);
					LiquidRenderer.SetShimmerVertexColors(ref colors, num3, num5, num6);
					Main.DrawTileInWater(drawOffset, num5, num6);
					Main.tileBatch.Draw(this._liquidTextures[num4].Value, new Vector2((float)(num5 << 4), (float)(num6 << 4)) + drawOffset + liquidOffset, sourceRectangle, colors, Vector2.Zero, 1f, SpriteEffects.None);
					sourceRectangle = ptr2->SourceRectangle;
					bool flag = sourceRectangle.X != 16 || sourceRectangle.Y % 80 != 48;
					if (flag || (num5 + num6) % 2 == 0)
					{
						sourceRectangle.X += 48;
						sourceRectangle.Y += 80 * this.GetShimmerFrame(flag, (float)num5, (float)num6);
						LiquidRenderer.SetShimmerVertexColors_Sparkle(ref colors, ptr2->Opacity, num5, num6, flag);
						Main.tileBatch.Draw(this._liquidTextures[num4].Value, new Vector2((float)(num5 << 4), (float)(num6 << 4)) + drawOffset + liquidOffset, sourceRectangle, colors, Vector2.Zero, 1f, SpriteEffects.None);
					}
					ptr2++;
					num2++;
				}
			}
			int value = Main.tileBatch.End();
			(isBackgroundDraw ? TimeLogger.LiquidBackgroundDrawCalls : TimeLogger.LiquidDrawCalls).Add(value);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x005D0F04 File Offset: 0x005CF104
		public static VertexColors SetShimmerVertexColors_Sparkle(ref VertexColors colors, float opacity, int x, int y, bool top)
		{
			colors.BottomLeftColor = LiquidRenderer.GetShimmerGlitterColor(top, (float)x, (float)(y + 1));
			colors.BottomRightColor = LiquidRenderer.GetShimmerGlitterColor(top, (float)(x + 1), (float)(y + 1));
			colors.TopLeftColor = LiquidRenderer.GetShimmerGlitterColor(top, (float)x, (float)y);
			colors.TopRightColor = LiquidRenderer.GetShimmerGlitterColor(top, (float)(x + 1), (float)y);
			colors.BottomLeftColor *= opacity;
			colors.BottomRightColor *= opacity;
			colors.TopLeftColor *= opacity;
			colors.TopRightColor *= opacity;
			return colors;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x005D0FC0 File Offset: 0x005CF1C0
		public static void SetShimmerVertexColors(ref VertexColors colors, float opacity, int x, int y)
		{
			colors.BottomLeftColor = Color.White;
			colors.BottomRightColor = Color.White;
			colors.TopLeftColor = Color.White;
			colors.TopRightColor = Color.White;
			colors.BottomLeftColor *= opacity;
			colors.BottomRightColor *= opacity;
			colors.TopLeftColor *= opacity;
			colors.TopRightColor *= opacity;
			colors.BottomLeftColor = new Color(colors.BottomLeftColor.ToVector4() * LiquidRenderer.GetShimmerBaseColor((float)x, (float)(y + 1)));
			colors.BottomRightColor = new Color(colors.BottomRightColor.ToVector4() * LiquidRenderer.GetShimmerBaseColor((float)(x + 1), (float)(y + 1)));
			colors.TopLeftColor = new Color(colors.TopLeftColor.ToVector4() * LiquidRenderer.GetShimmerBaseColor((float)x, (float)y));
			colors.TopRightColor = new Color(colors.TopRightColor.ToVector4() * LiquidRenderer.GetShimmerBaseColor((float)(x + 1), (float)y));
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x005D10ED File Offset: 0x005CF2ED
		public static float GetShimmerWave(ref float worldPositionX, ref float worldPositionY)
		{
			return (float)Math.Sin(((double)((worldPositionX + worldPositionY / 6f) / 10f) - Main.timeForVisualEffects / 360.0) * 6.2831854820251465);
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x005D1124 File Offset: 0x005CF324
		public static Color GetShimmerGlitterColor(bool top, float worldPositionX, float worldPositionY)
		{
			Color color = Main.hslToRgb((float)(((double)(worldPositionX + worldPositionY / 6f) + Main.timeForVisualEffects / 30.0) / 6.0) % 1f, 1f, 0.5f, byte.MaxValue);
			color.A = 0;
			return new Color(color.ToVector4() * LiquidRenderer.GetShimmerGlitterOpacity(top, worldPositionX, worldPositionY));
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x005D1194 File Offset: 0x005CF394
		public static float GetShimmerGlitterOpacity(bool top, float worldPositionX, float worldPositionY)
		{
			if (top)
			{
				return 0.5f;
			}
			float num = Utils.Remap((float)Math.Sin(((double)((worldPositionX + worldPositionY / 6f) / 10f) - Main.timeForVisualEffects / 360.0) * 6.2831854820251465), -0.5f, 1f, 0f, 0.35f, true);
			float num2 = (float)Math.Sin((double)(LiquidRenderer.SimpleWhiteNoise((uint)worldPositionX, (uint)worldPositionY) / 10f) + Main.timeForVisualEffects / 180.0);
			return Utils.Remap(num * num2, 0f, 0.5f, 0f, 1f, true);
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x005D1239 File Offset: 0x005CF439
		private static uint SimpleWhiteNoise(uint x, uint y)
		{
			x = 36469U * (x & 65535U) + (x >> 16);
			y = 18012U * (y & 65535U) + (y >> 16);
			return (x << 16) + y;
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x005D126C File Offset: 0x005CF46C
		public int GetShimmerFrame(bool top, float worldPositionX, float worldPositionY)
		{
			worldPositionX += 0.5f;
			worldPositionY += 0.5f;
			double num = (double)((worldPositionX + worldPositionY / 6f) / 10f) - Main.timeForVisualEffects / 360.0;
			if (!top)
			{
				num += (double)(worldPositionX + worldPositionY);
			}
			return ((int)num % 16 + 16) % 16;
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x005D12C4 File Offset: 0x005CF4C4
		public static Vector4 GetShimmerBaseColor(float worldPositionX, float worldPositionY)
		{
			float shimmerWave = LiquidRenderer.GetShimmerWave(ref worldPositionX, ref worldPositionY);
			return Vector4.Lerp(new Vector4(0.64705884f, 0.50980395f, 0.93333334f, 1f), new Vector4(0.8039216f, 0.8039216f, 1f, 1f), 0.1f + shimmerWave * 0.4f);
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x005D1320 File Offset: 0x005CF520
		public bool HasFullWater(int x, int y)
		{
			x -= this._drawArea.X;
			y -= this._drawArea.Y;
			int num = x * this._drawArea.Height + y;
			return num < 0 || num >= this._drawCache.Length || (this._drawCache[num].IsVisible && !this._drawCache[num].IsSurfaceLiquid);
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x005D1398 File Offset: 0x005CF598
		public void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseLiquidRenderer)
			{
				return;
			}
			float num = Main.windSpeedCurrent * 25f;
			if (num < 0f)
			{
				num -= 6f;
			}
			else
			{
				num += 6f;
			}
			this._frameState += num * (float)gameTime.ElapsedGameTime.TotalSeconds;
			this._waterfallFrameState += 0.5f * (float)gameTime.ElapsedGameTime.TotalSeconds;
			if (this._frameState < 0f)
			{
				this._frameState += 16f;
			}
			this._frameState %= 16f;
			this._waterfallFrameState %= 16f;
			this._animationFrame = (int)this._frameState;
			this._waterfallAnimationFrame = (int)this._waterfallFrameState;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x005D1470 File Offset: 0x005CF670
		public void PrepareDraw(Rectangle drawArea)
		{
			this.InternalPrepareDraw(drawArea);
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x005D147C File Offset: 0x005CF67C
		public void SetWaveMaskData(ref Texture2D texture)
		{
			try
			{
				if (texture == null || texture.Width < this._drawArea.Height || texture.Height < this._drawArea.Width)
				{
					Console.WriteLine("WaveMaskData texture recreated. {0}x{1}", this._drawArea.Height, this._drawArea.Width);
					if (texture != null)
					{
						try
						{
							texture.Dispose();
						}
						catch
						{
						}
					}
					texture = new Texture2D(Main.instance.GraphicsDevice, this._drawArea.Height, this._drawArea.Width, false, SurfaceFormat.Color);
				}
				texture.SetData<Color>(0, new Rectangle?(new Rectangle(0, 0, this._drawArea.Height, this._drawArea.Width)), this._waveMask, 0, this._drawArea.Width * this._drawArea.Height);
			}
			catch
			{
				texture = new Texture2D(Main.instance.GraphicsDevice, this._drawArea.Height, this._drawArea.Width, false, SurfaceFormat.Color);
				texture.SetData<Color>(0, new Rectangle?(new Rectangle(0, 0, this._drawArea.Height, this._drawArea.Width)), this._waveMask, 0, this._drawArea.Width * this._drawArea.Height);
			}
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x005D15F4 File Offset: 0x005CF7F4
		public Rectangle GetCachedDrawArea()
		{
			return this._drawArea;
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x005D15FC File Offset: 0x005CF7FC
		// Note: this type is marked as 'beforefieldinit'.
		static LiquidRenderer()
		{
			byte[] array = new byte[5];
			array[1] = 200;
			array[2] = 240;
			LiquidRenderer.VISCOSITY_MASK = array;
		}

		// Token: 0x040062D8 RID: 25304
		private const int ANIMATION_FRAME_COUNT = 16;

		// Token: 0x040062D9 RID: 25305
		private const int CACHE_PADDING = 2;

		// Token: 0x040062DA RID: 25306
		private const int CACHE_PADDING_2 = 4;

		// Token: 0x040062DB RID: 25307
		private static readonly int[] WATERFALL_LENGTH = new int[]
		{
			10,
			3,
			2,
			10
		};

		// Token: 0x040062DC RID: 25308
		private static readonly float[] DEFAULT_OPACITY = new float[]
		{
			0.6f,
			0.95f,
			0.95f,
			0.75f
		};

		// Token: 0x040062DD RID: 25309
		private static readonly byte[] WAVE_MASK_STRENGTH = new byte[5];

		// Token: 0x040062DE RID: 25310
		private static readonly byte[] VISCOSITY_MASK;

		// Token: 0x040062E0 RID: 25312
		public const float MIN_LIQUID_SIZE = 0.25f;

		// Token: 0x040062E1 RID: 25313
		public static LiquidRenderer Instance;

		// Token: 0x040062E2 RID: 25314
		private readonly Asset<Texture2D>[] _liquidTextures = new Asset<Texture2D>[15];

		// Token: 0x040062E3 RID: 25315
		private LiquidRenderer.LiquidCache[] _cache = new LiquidRenderer.LiquidCache[1];

		// Token: 0x040062E4 RID: 25316
		private LiquidRenderer.LiquidDrawCache[] _drawCache = new LiquidRenderer.LiquidDrawCache[1];

		// Token: 0x040062E5 RID: 25317
		private LiquidRenderer.SpecialLiquidDrawCache[] _drawCacheForShimmer = new LiquidRenderer.SpecialLiquidDrawCache[1];

		// Token: 0x040062E6 RID: 25318
		private int _animationFrame;

		// Token: 0x040062E7 RID: 25319
		private int _waterfallAnimationFrame;

		// Token: 0x040062E8 RID: 25320
		private Rectangle _drawArea = new Rectangle(0, 0, 1, 1);

		// Token: 0x040062E9 RID: 25321
		private readonly UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x040062EA RID: 25322
		private Color[] _waveMask = new Color[1];

		// Token: 0x040062EB RID: 25323
		private float _frameState;

		// Token: 0x040062EC RID: 25324
		private float _waterfallFrameState;

		// Token: 0x0200059D RID: 1437
		private struct LiquidCache
		{
			// Token: 0x040062ED RID: 25325
			public float LiquidLevel;

			// Token: 0x040062EE RID: 25326
			public float VisibleLiquidLevel;

			// Token: 0x040062EF RID: 25327
			public float Opacity;

			// Token: 0x040062F0 RID: 25328
			public bool IsSolid;

			// Token: 0x040062F1 RID: 25329
			public bool IsHalfBrick;

			// Token: 0x040062F2 RID: 25330
			public bool HasLiquid;

			// Token: 0x040062F3 RID: 25331
			public bool HasVisibleLiquid;

			// Token: 0x040062F4 RID: 25332
			public bool HasWall;

			// Token: 0x040062F5 RID: 25333
			public Point FrameOffset;

			// Token: 0x040062F6 RID: 25334
			public bool HasLeftEdge;

			// Token: 0x040062F7 RID: 25335
			public bool HasRightEdge;

			// Token: 0x040062F8 RID: 25336
			public bool HasTopEdge;

			// Token: 0x040062F9 RID: 25337
			public bool HasBottomEdge;

			// Token: 0x040062FA RID: 25338
			public float LeftWall;

			// Token: 0x040062FB RID: 25339
			public float RightWall;

			// Token: 0x040062FC RID: 25340
			public float BottomWall;

			// Token: 0x040062FD RID: 25341
			public float TopWall;

			// Token: 0x040062FE RID: 25342
			public float VisibleLeftWall;

			// Token: 0x040062FF RID: 25343
			public float VisibleRightWall;

			// Token: 0x04006300 RID: 25344
			public float VisibleBottomWall;

			// Token: 0x04006301 RID: 25345
			public float VisibleTopWall;

			// Token: 0x04006302 RID: 25346
			public byte Type;

			// Token: 0x04006303 RID: 25347
			public byte VisibleType;
		}

		// Token: 0x0200059E RID: 1438
		private struct LiquidDrawCache
		{
			// Token: 0x04006304 RID: 25348
			public Rectangle SourceRectangle;

			// Token: 0x04006305 RID: 25349
			public Vector2 LiquidOffset;

			// Token: 0x04006306 RID: 25350
			public bool IsVisible;

			// Token: 0x04006307 RID: 25351
			public float Opacity;

			// Token: 0x04006308 RID: 25352
			public byte Type;

			// Token: 0x04006309 RID: 25353
			public bool IsSurfaceLiquid;

			// Token: 0x0400630A RID: 25354
			public bool HasWall;
		}

		// Token: 0x0200059F RID: 1439
		private struct SpecialLiquidDrawCache
		{
			// Token: 0x0400630B RID: 25355
			public int X;

			// Token: 0x0400630C RID: 25356
			public int Y;

			// Token: 0x0400630D RID: 25357
			public Rectangle SourceRectangle;

			// Token: 0x0400630E RID: 25358
			public Vector2 LiquidOffset;

			// Token: 0x0400630F RID: 25359
			public bool IsVisible;

			// Token: 0x04006310 RID: 25360
			public float Opacity;

			// Token: 0x04006311 RID: 25361
			public byte Type;

			// Token: 0x04006312 RID: 25362
			public bool IsSurfaceLiquid;

			// Token: 0x04006313 RID: 25363
			public bool HasWall;
		}
	}
}
