using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using ReLogic.Graphics;
using ReLogic.OS;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;
using Terraria.Utilities;
using Terraria.Utilities.Terraria.Utilities;

namespace Terraria
{
	// Token: 0x020000CD RID: 205
	public static class Utils
	{
		// Token: 0x06001254 RID: 4692 RVA: 0x00017F6D File Offset: 0x0001616D
		public static Color ColorLerp_BlackToWhite(float percent)
		{
			return Color.Lerp(Color.Black, Color.White, percent);
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x004284D4 File Offset: 0x004266D4
		public static double Lerp(double value1, double value2, double amount)
		{
			return value1 + (value2 - value1) * amount;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x004284DD File Offset: 0x004266DD
		public static Vector2 Round(Vector2 input)
		{
			return new Vector2((float)Math.Round((double)input.X), (float)Math.Round((double)input.Y));
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x004284FE File Offset: 0x004266FE
		public static bool IsPowerOfTwo(int x)
		{
			return x != 0 && (x & x - 1) == 0;
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0042850D File Offset: 0x0042670D
		public static float SmoothStep(float min, float max, float x)
		{
			return MathHelper.Clamp((x - min) / (max - min), 0f, 1f);
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00428525 File Offset: 0x00426725
		public static double SmoothStep(double min, double max, double x)
		{
			return Utils.Clamp<double>((x - min) / (max - min), 0.0, 1.0);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00428545 File Offset: 0x00426745
		public static float UnclampedSmoothStep(float min, float max, float x)
		{
			return (x - min) / (max - min);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00428545 File Offset: 0x00426745
		public static double UnclampedSmoothStep(double min, double max, double x)
		{
			return (x - min) / (max - min);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00428550 File Offset: 0x00426750
		public static void CycleControlControl_ClickHold(ref ButtonControlMode mode)
		{
			ButtonControlMode buttonControlMode = mode;
			if (buttonControlMode != ButtonControlMode.Hold)
			{
				if (buttonControlMode != ButtonControlMode.Click)
				{
				}
				mode = ButtonControlMode.Hold;
				return;
			}
			mode = ButtonControlMode.Click;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00428570 File Offset: 0x00426770
		public static void CycleControlControl_OffOnClickHold(ref ButtonControlMode mode)
		{
			switch (mode)
			{
			case ButtonControlMode.Hold:
				mode = ButtonControlMode.Click;
				return;
			case ButtonControlMode.Click:
				mode = ButtonControlMode.OnAlways;
				return;
			case ButtonControlMode.OnAlways:
				mode = ButtonControlMode.OffAlways;
				return;
			default:
				mode = ButtonControlMode.Hold;
				return;
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x004285A8 File Offset: 0x004267A8
		public static Dictionary<string, string> ParseArguements(string[] args)
		{
			string text = null;
			string text2 = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i].Length != 0)
				{
					if (args[i][0] == '-' || args[i][0] == '+')
					{
						if (text != null)
						{
							dictionary.Add(text.ToLower(), text2);
						}
						text = args[i];
						text2 = "";
					}
					else
					{
						if (text2 != "")
						{
							text2 += " ";
						}
						text2 += args[i];
					}
				}
			}
			if (text != null)
			{
				dictionary.Add(text.ToLower(), text2);
			}
			return dictionary;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00428654 File Offset: 0x00426854
		public static void Swap<T>(ref T t1, ref T t2)
		{
			T t3 = t1;
			t1 = t2;
			t2 = t3;
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0042867B File Offset: 0x0042687B
		public static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
		{
			if (value.CompareTo(max) > 0)
			{
				return max;
			}
			if (value.CompareTo(min) < 0)
			{
				return min;
			}
			return value;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x004286A4 File Offset: 0x004268A4
		public static Rectangle Clamp(Rectangle r, Rectangle bounds)
		{
			return new Rectangle(Utils.Clamp<int>(r.X, bounds.Left, bounds.Right - r.Width), Utils.Clamp<int>(r.Y, bounds.Top, bounds.Bottom - r.Height), r.Width, r.Height);
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00428702 File Offset: 0x00426902
		public static float Turn01ToCyclic010(float value)
		{
			return 1f - ((float)Math.Cos((double)(value * 6.2831855f)) * 0.5f + 0.5f);
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00428724 File Offset: 0x00426924
		public static float PingPongFrom01To010(float value)
		{
			value %= 1f;
			if (value < 0f)
			{
				value += 1f;
			}
			if (value >= 0.5f)
			{
				return 2f - value * 2f;
			}
			return value * 2f;
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00428760 File Offset: 0x00426960
		public static void Shift<T>(T[] array, int n)
		{
			if (n == 0 || n >= array.Length || n <= -array.Length)
			{
				return;
			}
			if (n > 0)
			{
				if (n < array.Length)
				{
					Array.Copy(array, 0, array, n, array.Length - n);
					return;
				}
			}
			else if (n > -array.Length)
			{
				Array.Copy(array, -n, array, 0, array.Length + n);
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x004287B0 File Offset: 0x004269B0
		public static float MultiLerp(float percent, params float[] floats)
		{
			float num = 1f / ((float)floats.Length - 1f);
			float num2 = num;
			int num3 = 0;
			while (percent / num2 > 1f && num3 < floats.Length - 2)
			{
				num2 += num;
				num3++;
			}
			return MathHelper.Lerp(floats[num3], floats[num3 + 1], (percent - num * (float)num3) / num);
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00428804 File Offset: 0x00426A04
		public static Color MultiLerp(float percent, params Color[] colors)
		{
			float num = 1f / ((float)colors.Length - 1f);
			float num2 = num;
			int num3 = 0;
			while (percent / num2 > 1f && num3 < colors.Length - 2)
			{
				num2 += num;
				num3++;
			}
			return Color.Lerp(colors[num3], colors[num3 + 1], (percent - num * (float)num3) / num);
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00428860 File Offset: 0x00426A60
		public static float WrappedLerp(float value1, float value2, float percent)
		{
			float num = percent * 2f;
			if (num > 1f)
			{
				num = 2f - num;
			}
			return MathHelper.Lerp(value1, value2, num);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0042888D File Offset: 0x00426A8D
		public static float GetLerpValue(float from, float to, float t, bool clamped = false)
		{
			if (clamped)
			{
				if (from < to)
				{
					if (t < from)
					{
						return 0f;
					}
					if (t > to)
					{
						return 1f;
					}
				}
				else
				{
					if (t < to)
					{
						return 1f;
					}
					if (t > from)
					{
						return 0f;
					}
				}
			}
			return (t - from) / (to - from);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x004288C5 File Offset: 0x00426AC5
		public static float Remap(float fromValue, float fromMin, float fromMax, float toMin, float toMax, bool clamped = true)
		{
			return MathHelper.Lerp(toMin, toMax, Utils.GetLerpValue(fromMin, fromMax, fromValue, clamped));
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x004288D9 File Offset: 0x00426AD9
		public static double Remap(double fromValue, double fromMin, double fromMax, double toMin, double toMax, bool clamped = true)
		{
			return Utils.Lerp(toMin, toMax, Utils.GetLerpValue(fromMin, fromMax, fromValue, clamped));
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x004288ED File Offset: 0x00426AED
		public static double EaseOutBounce(double x)
		{
			return Utils.BounceEaseOut(x, 4, 2.0);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00428900 File Offset: 0x00426B00
		private static double BounceEaseOut(double t, int bounces, double elasticity)
		{
			double num = (double)bounces * 3.141592653589793;
			double num2 = Math.Pow(1.0 - t, elasticity);
			double num3 = Math.Abs(Math.Sin(t * num));
			return 1.0 - num2 * num3;
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00428947 File Offset: 0x00426B47
		public static double EaseInCirc(double x)
		{
			return 1.0 - Math.Sqrt(1.0 - x * x);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00428965 File Offset: 0x00426B65
		public static double EaseOutCirc(double x)
		{
			return Math.Sqrt(1.0 - Math.Pow(x - 1.0, 2.0));
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00428990 File Offset: 0x00426B90
		public static void GetPortraitMovement(double t, out double offsetX, out double scaleX)
		{
			t %= 1.0;
			double num = 0.16666666666666666;
			int num2 = (int)(t / num);
			double num3 = t % num / num;
			offsetX = 0.0;
			scaleX = 1.0;
			switch (num2)
			{
			case 0:
				offsetX = 0.0;
				scaleX = 1.0 - 2.0 * num3;
				return;
			case 1:
				offsetX = 0.0 - 0.5 * Utils.EaseOutCirc(num3);
				scaleX = -1.0;
				return;
			case 2:
				offsetX = -0.5 - 0.5 * Utils.EaseOutCirc(num3);
				scaleX = -1.0;
				return;
			case 3:
				offsetX = -1.0;
				scaleX = -1.0 + 2.0 * num3;
				return;
			case 4:
				offsetX = -1.0 + 0.5 * Utils.EaseOutCirc(num3);
				scaleX = 1.0;
				return;
			case 5:
				offsetX = -0.5 + 0.5 * Utils.EaseOutCirc(num3);
				scaleX = 1.0;
				return;
			default:
				return;
			}
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00428ADC File Offset: 0x00426CDC
		public static Color ShiftHue(Color color, float hueShift, float luminanceShift, float saturationBoost)
		{
			Vector3 vector = Main.rgbToHsl(color);
			float num = (vector.X + hueShift) % 1f;
			if (num < 0f)
			{
				num += 1f;
			}
			return Main.hslToRgb(num, vector.Y + saturationBoost, Utils.Clamp<float>(vector.Z + luminanceShift, 0f, 1f), color.A);
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00428B3C File Offset: 0x00426D3C
		public static Color ShiftBlueToCyanTheme(Color color)
		{
			return Utils.ShiftHue(color, -0.04f, 0.04f, 0.2f);
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00428B60 File Offset: 0x00426D60
		public static void ClampWithinWorld(ref int minX, ref int minY, ref int maxX, ref int maxY, bool lastValuesInclusiveToIteration = false, int fluffX = 0, int fluffY = 0)
		{
			int num = lastValuesInclusiveToIteration ? 1 : 0;
			minX = Utils.Clamp<int>(minX, fluffX, Main.maxTilesX - num - fluffX);
			maxX = Utils.Clamp<int>(maxX, fluffX, Main.maxTilesX - num - fluffX);
			minY = Utils.Clamp<int>(minY, fluffY, Main.maxTilesY - num - fluffY);
			maxY = Utils.Clamp<int>(maxY, fluffY, Main.maxTilesY - num - fluffY);
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00428BCA File Offset: 0x00426DCA
		public static void DrawNotificationIcon(SpriteBatch spritebatch, Rectangle hitbox, float rotationMultiplier = 1f, bool worldSpace = false)
		{
			Utils.DrawNotificationIcon(spritebatch, hitbox.BottomRight() + new Vector2(-7f, -6f), rotationMultiplier, worldSpace, 1f);
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00428BF4 File Offset: 0x00426DF4
		public static void DrawNotificationIcon(SpriteBatch spritebatch, Vector2 position, float rotationMultiplier = 1f, bool worldSpace = false, float scaleMultiplier = 1f)
		{
			Texture2D value = Main.Assets.Request<Texture2D>("Images/UI/UI_quickicon1", 1).Value;
			float amount = (float)Math.Sin((double)(6.2831855f * (Main.GlobalTimeWrappedHourly % 1f / 1f))) * 0.5f + 0.5f;
			Color color = Color.White;
			float num = (float)Math.Sin((double)(Main.GlobalTimeWrappedHourly % 2f / 2f * 6.2831855f)) * 6.2831855f * 0.035f * rotationMultiplier;
			if (worldSpace)
			{
				color = Lighting.GetColor(position.ToTileCoordinates());
				position -= Main.screenPosition;
				if (Main.LocalPlayer.gravDir == -1f)
				{
					num += 3.1415927f;
					position = Main.ReverseGravitySupport(position, 0f);
				}
			}
			Color value2 = color;
			value2.A /= 2;
			Color color2 = Color.Lerp(color, value2, amount);
			spritebatch.Draw(value, position, null, color2, num, new Vector2((float)(value.Width / 2), (float)(value.Height - 4)), scaleMultiplier, SpriteEffects.None, 0f);
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00428D0C File Offset: 0x00426F0C
		public static Vector2 ConstrainedToPointInRectangle(Rectangle bounds, Vector2 centerTestPosition)
		{
			if (bounds.Contains(centerTestPosition.ToPoint()))
			{
				return centerTestPosition;
			}
			Vector2 vector = new Vector2((float)bounds.Center.X, (float)bounds.Center.Y);
			Vector2 vector2 = vector - centerTestPosition;
			float val = (vector2.X == 0f) ? float.MaxValue : Math.Abs((vector.X - (float)(bounds.Width / 2) - centerTestPosition.X) / vector2.X);
			float val2 = (vector2.Y == 0f) ? float.MaxValue : Math.Abs((vector.Y - (float)(bounds.Height / 2) - centerTestPosition.Y) / vector2.Y);
			float scaleFactor = Math.Min(val, val2);
			Vector2 vector3 = centerTestPosition + vector2 * scaleFactor;
			vector3.X = MathHelper.Clamp(vector3.X, (float)bounds.Left, (float)bounds.Right);
			vector3.Y = MathHelper.Clamp(vector3.Y, (float)bounds.Top, (float)bounds.Bottom);
			return vector3;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00428E20 File Offset: 0x00427020
		private static bool CheckForGoodTeleportationSpot_CheckNoInvalidTiles(int tpx, int tpy, Utils.RandomTeleportationAttemptSettings settings)
		{
			if (settings.tilesToAvoidRange > 0 && settings.tilesToAvoid != null)
			{
				int tilesToAvoidRange = settings.tilesToAvoidRange;
				for (int i = -tilesToAvoidRange; i <= tilesToAvoidRange; i++)
				{
					for (int j = -tilesToAvoidRange; j <= tilesToAvoidRange; j++)
					{
						int num = tpx + i;
						int num2 = tpy + j;
						if (WorldGen.InWorld(num, num2, 2))
						{
							Tile tile = Main.tile[num, num2];
							if (tile != null && tile.active())
							{
								ushort type = tile.type;
								for (int k = 0; k < settings.tilesToAvoid.Length; k++)
								{
									if ((int)type == settings.tilesToAvoid[k])
									{
										return false;
									}
								}
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00428EC8 File Offset: 0x004270C8
		public static Vector2 CheckForGoodTeleportationSpot(ref bool canSpawn, int teleportStartX, int teleportRangeX, int teleportStartY, int teleportRangeY, Utils.RandomTeleportationAttemptSettings settings)
		{
			int num = (int)settings.teleporteeSize.X;
			int num2 = (int)settings.teleporteeSize.Y;
			Vector2 teleporteeVelocity = settings.teleporteeVelocity;
			float teleporteeGravityDirection = settings.teleporteeGravityDirection;
			Rectangle rectangle = new Rectangle(teleportStartX, teleportStartY, teleportRangeX + 1, teleportRangeY + 1);
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = num;
			Vector2 vector = new Vector2((float)num4, (float)num5) * 16f + new Vector2((float)(-(float)num6 / 2 + 8), (float)(-(float)num2));
			while (!canSpawn && num3 < settings.attemptsBeforeGivingUp)
			{
				num3++;
				num4 = Main.rand.Next(rectangle.Left, rectangle.Right + 1);
				num5 = Main.rand.Next(rectangle.Top, rectangle.Bottom + 1);
				int num7 = 45;
				num4 = (int)MathHelper.Clamp((float)num4, (float)num7, (float)(Main.maxTilesX - num7));
				num5 = (int)MathHelper.Clamp((float)num5, (float)num7, (float)(Main.maxTilesY - num7));
				if (!settings.strictRange || rectangle.Contains(new Point(num4, num5)))
				{
					vector = new Vector2((float)num4, (float)num5) * 16f + new Vector2((float)(-(float)num6 / 2 + 8), (float)(-(float)num2));
					if (!Collision.SolidCollision(vector, num6, num2))
					{
						if (Main.tile[num4, num5] == null)
						{
							Main.tile[num4, num5] = new Tile();
						}
						Tile tile = Main.tile[num4, num5];
						if ((!settings.avoidWalls || tile.wall <= 0) && (tile.wall != 87 || NPC.downedPlantBoss) && (!Main.wallDungeon[(int)tile.wall] || (double)num5 <= Main.worldSurface || NPC.downedBoss3) && Utils.CheckForGoodTeleportationSpot_CheckNoInvalidTiles(num4, num5, settings))
						{
							bool flag = false;
							int i = 0;
							while (i < settings.maximumFallDistanceFromOrignalPoint)
							{
								if (settings.strictRange && !rectangle.Contains(new Point(num4, num5 + i)))
								{
									flag = true;
									break;
								}
								if (Main.tile[num4, num5 + i] == null)
								{
									Main.tile[num4, num5 + i] = new Tile();
								}
								Tile tile2 = Main.tile[num4, num5 + i];
								vector = new Vector2((float)num4, (float)(num5 + i)) * 16f + new Vector2((float)(-(float)num6 / 2 + 8), (float)(-(float)num2));
								Collision.SlopeCollision(vector, teleporteeVelocity, num6, num2, teleporteeGravityDirection, false, false);
								if (!Collision.SolidCollision(vector, num6, num2 + 1, settings.allowSolidTopFloor))
								{
									i++;
								}
								else
								{
									if (tile2.active() && !tile2.inActive() && Main.tileSolid[(int)tile2.type])
									{
										break;
									}
									i++;
								}
							}
							if (!flag)
							{
								int num8 = (int)vector.X / 16;
								int num9 = (int)vector.Y / 16;
								if (Utils.CheckForGoodTeleportationSpot_CheckNoInvalidTiles(num8, num9, settings))
								{
									int num10 = (int)(vector.X + (float)num6 * 0.5f) / 16;
									int num11 = (int)(vector.Y + (float)num2) / 16;
									Tile tileSafely = Framing.GetTileSafely(num8, num9);
									Tile tileSafely2 = Framing.GetTileSafely(num10, num11);
									Tile tileSafely3 = Framing.GetTileSafely(num10 - 1, num11);
									Tile tileSafely4 = Framing.GetTileSafely(num10 + 1, num11);
									if ((settings.specializedConditions == null || settings.specializedConditions(num10, num11, tileSafely2, tileSafely3, tileSafely4)) && (!settings.avoidAnyLiquid || tileSafely2.liquid <= 0))
									{
										if (settings.mostlySolidFloor)
										{
											bool flag2;
											bool flag3;
											if (settings.allowSolidTopFloor)
											{
												flag2 = (!tileSafely3.inActive() && WorldGen.SolidTileAllowBottomSlope(num10 - 1, num11));
												flag3 = (!tileSafely4.inActive() && WorldGen.SolidTileAllowBottomSlope(num10 + 1, num11));
											}
											else
											{
												flag2 = (tileSafely3.active() && !tileSafely3.inActive() && Main.tileSolid[(int)tileSafely3.type] && !Main.tileSolidTop[(int)tileSafely3.type]);
												flag3 = (tileSafely4.active() && !tileSafely4.inActive() && Main.tileSolid[(int)tileSafely4.type] && !Main.tileSolidTop[(int)tileSafely4.type]);
											}
											if (!flag2 && !flag3)
											{
												continue;
											}
										}
										if ((!settings.avoidWalls || tileSafely.wall <= 0) && (!settings.avoidAnyLiquid || !Collision.WetCollision(vector, num6, num2)) && (!settings.avoidLava || !Collision.LavaCollision(vector, num6, num2)) && (!settings.avoidHurtTiles || !Collision.AnyHurtingTiles(vector, num6, num2)) && !Collision.SolidCollision(vector, num6, num2, settings.allowSolidTopFloor) && i < settings.maximumFallDistanceFromOrignalPoint - 1)
										{
											Vector2 vector2 = Vector2.UnitX * 16f;
											if (!(Collision.TileCollision(vector - vector2, vector2, num, num2, false, false, (int)teleporteeGravityDirection, false, false, true) != vector2))
											{
												vector2 = -Vector2.UnitX * 16f;
												if (!(Collision.TileCollision(vector - vector2, vector2, num, num2, false, false, (int)teleporteeGravityDirection, false, false, true) != vector2))
												{
													vector2 = Vector2.UnitY * 16f;
													if (!(Collision.TileCollision(vector - vector2, vector2, num, num2, false, false, (int)teleporteeGravityDirection, false, false, true) != vector2))
													{
														vector2 = -Vector2.UnitY * 16f;
														if (!(Collision.TileCollision(vector - vector2, vector2, num, num2, false, false, (int)teleporteeGravityDirection, false, false, true) != vector2) && (!Main.dualDungeonsSeed || !UnbreakableWallScan.InsideUnbreakableWalls(new Point(num8, num9))))
														{
															canSpawn = true;
															num5 += i;
															break;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return vector;
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x004294CC File Offset: 0x004276CC
		public static Utils.ChaseResults GetChaseResults(Vector2 chaserPosition, float chaserSpeed, Vector2 runnerPosition, Vector2 runnerVelocity)
		{
			Utils.ChaseResults chaseResults = default(Utils.ChaseResults);
			if (chaserPosition == runnerPosition)
			{
				return new Utils.ChaseResults
				{
					InterceptionHappens = true,
					InterceptionPosition = chaserPosition,
					InterceptionTime = 0f,
					ChaserVelocity = Vector2.Zero
				};
			}
			if (chaserSpeed <= 0f)
			{
				return default(Utils.ChaseResults);
			}
			Vector2 value = chaserPosition - runnerPosition;
			float num = value.Length();
			float num2 = runnerVelocity.Length();
			if (num2 == 0f)
			{
				chaseResults.InterceptionTime = num / chaserSpeed;
				chaseResults.InterceptionPosition = runnerPosition;
			}
			else
			{
				float a = chaserSpeed * chaserSpeed - num2 * num2;
				float b = 2f * Vector2.Dot(value, runnerVelocity);
				float c = -num * num;
				float num3;
				float num4;
				if (!Utils.SolveQuadratic(a, b, c, out num3, out num4))
				{
					return default(Utils.ChaseResults);
				}
				if (num3 < 0f && num4 < 0f)
				{
					return default(Utils.ChaseResults);
				}
				if (num3 > 0f && num4 > 0f)
				{
					chaseResults.InterceptionTime = Math.Min(num3, num4);
				}
				else
				{
					chaseResults.InterceptionTime = Math.Max(num3, num4);
				}
				chaseResults.InterceptionPosition = runnerPosition + runnerVelocity * chaseResults.InterceptionTime;
			}
			chaseResults.ChaserVelocity = (chaseResults.InterceptionPosition - chaserPosition) / chaseResults.InterceptionTime;
			chaseResults.InterceptionHappens = true;
			return chaseResults;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00429630 File Offset: 0x00427830
		public static float GetJumpForce(float jumpHeight, float atGravity)
		{
			return (float)Math.Sqrt((double)(jumpHeight / atGravity * 2f)) * atGravity;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00429654 File Offset: 0x00427854
		public static float GetJumpTimeToApex(float jumpHeight, float atGravity)
		{
			return (float)Math.Sqrt((double)(jumpHeight / atGravity * 2f));
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00429674 File Offset: 0x00427874
		public static Vector2 FactorAcceleration(Vector2 currentVelocity, float timeToInterception, Vector2 descendOfProjectile, int framesOfLenience)
		{
			float num = Math.Max(0f, timeToInterception - (float)framesOfLenience);
			Vector2 value = descendOfProjectile * (num * num) / 2f / timeToInterception;
			return currentVelocity - value;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x004296B4 File Offset: 0x004278B4
		public static bool SolveQuadratic(float a, float b, float c, out float result1, out float result2)
		{
			float num = b * b - 4f * a * c;
			result1 = 0f;
			result2 = 0f;
			if (num > 0f)
			{
				result1 = (-b + (float)Math.Sqrt((double)num)) / (2f * a);
				result2 = (-b - (float)Math.Sqrt((double)num)) / (2f * a);
				return true;
			}
			if (num < 0f)
			{
				return false;
			}
			result1 = (result2 = (-b + (float)Math.Sqrt((double)num)) / (2f * a));
			return true;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0042973C File Offset: 0x0042793C
		public static double GetLerpValue(double from, double to, double t, bool clamped = false)
		{
			if (clamped)
			{
				if (from < to)
				{
					if (t < from)
					{
						return 0.0;
					}
					if (t > to)
					{
						return 1.0;
					}
				}
				else
				{
					if (t < to)
					{
						return 1.0;
					}
					if (t > from)
					{
						return 0.0;
					}
				}
			}
			return (t - from) / (to - from);
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00429790 File Offset: 0x00427990
		public static float GetDayTimeAs24FloatStartingFromMidnight()
		{
			if (Main.dayTime)
			{
				return 4.5f + (float)(Main.time / 54000.0) * 15f;
			}
			return 19.5f + (float)(Main.time / 32400.0) * 9f;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x004297DD File Offset: 0x004279DD
		public static Vector2 GetDayTimeAsDirectionIn24HClock()
		{
			return Utils.GetDayTimeAsDirectionIn24HClock(Utils.GetDayTimeAs24FloatStartingFromMidnight());
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x004297EC File Offset: 0x004279EC
		public static Vector2 GetDayTimeAsDirectionIn24HClock(float timeFrom0To24)
		{
			return new Vector2(0f, -1f).RotatedBy((double)(timeFrom0To24 / 24f * 6.2831855f), default(Vector2));
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00429824 File Offset: 0x00427A24
		public static string[] ConvertMonoArgsToDotNet(string[] brokenArgs)
		{
			ArrayList arrayList = new ArrayList();
			string text = "";
			for (int i = 0; i < brokenArgs.Length; i++)
			{
				if (brokenArgs[i].StartsWith("-"))
				{
					if (text != "")
					{
						arrayList.Add(text);
						text = "";
					}
					else
					{
						arrayList.Add("");
					}
					arrayList.Add(brokenArgs[i]);
				}
				else
				{
					if (text != "")
					{
						text += " ";
					}
					text += brokenArgs[i];
				}
			}
			arrayList.Add(text);
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x004298D0 File Offset: 0x00427AD0
		public static T Max<T>(params T[] args) where T : IComparable
		{
			T result = args[0];
			for (int i = 1; i < args.Length; i++)
			{
				if (result.CompareTo(args[i]) < 0)
				{
					result = args[i];
				}
			}
			return result;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00429918 File Offset: 0x00427B18
		public static float LineRectangleDistance(Rectangle rect, Vector2 lineStart, Vector2 lineEnd)
		{
			Vector2 vector = rect.TopLeft();
			Vector2 vector2 = rect.TopRight();
			Vector2 vector3 = rect.BottomLeft();
			Vector2 vector4 = rect.BottomRight();
			if (lineStart.Between(vector, vector4) || lineEnd.Between(vector, vector4))
			{
				return 0f;
			}
			float value = vector.Distance(vector.ClosestPointOnLine(lineStart, lineEnd));
			float value2 = vector2.Distance(vector2.ClosestPointOnLine(lineStart, lineEnd));
			float value3 = vector3.Distance(vector3.ClosestPointOnLine(lineStart, lineEnd));
			float value4 = vector4.Distance(vector4.ClosestPointOnLine(lineStart, lineEnd));
			return MathHelper.Min(value, MathHelper.Min(value2, MathHelper.Min(value3, value4)));
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x004299B0 File Offset: 0x00427BB0
		public static List<List<TextSnippet>> WordwrapStringSmart(string text, Color c, DynamicSpriteFont font, float maxWidth = -1f, int maxLines = -1)
		{
			List<List<TextSnippet>> list = new List<List<TextSnippet>>();
			List<TextSnippet> list2 = new List<TextSnippet>();
			list.Add(list2);
			foreach (PositionedSnippet positionedSnippet in ChatManager.LayoutSnippets(font, ChatManager.ParseMessage(text, c), Vector2.One, maxWidth))
			{
				while (positionedSnippet.Line >= list.Count)
				{
					if (list.Count == maxLines)
					{
						return list;
					}
					list.Add(list2 = new List<TextSnippet>());
				}
				list2.Add(positionedSnippet.Snippet);
			}
			return list;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00429A54 File Offset: 0x00427C54
		public static string[] WordwrapString(string text, DynamicSpriteFont font, int maxWidth, int maxLines, out int lineAmount)
		{
			string[] array = font.CreateWrappedText(text, (float)maxWidth, Language.ActiveCulture.CultureInfo).Split(new char[]
			{
				'\n'
			});
			lineAmount = Math.Min(array.Length, maxLines);
			string[] array2 = new string[maxLines];
			Array.Copy(array, array2, lineAmount);
			return array2;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00429AA4 File Offset: 0x00427CA4
		public static string[] WordwrapStringLegacy(string text, DynamicSpriteFont font, int maxWidth, int maxLines, out int lineAmount)
		{
			string[] array = new string[maxLines];
			int num = 0;
			List<string> list = new List<string>(text.Split(new char[]
			{
				'\n'
			}));
			List<string> list2 = new List<string>(list[0].Split(new char[]
			{
				' '
			}));
			int num2 = 1;
			while (num2 < list.Count && num2 < maxLines)
			{
				list2.Add("\n");
				list2.AddRange(list[num2].Split(new char[]
				{
					' '
				}));
				num2++;
			}
			bool flag = true;
			while (list2.Count > 0)
			{
				string text2 = list2[0];
				string str = " ";
				if (list2.Count == 1)
				{
					str = "";
				}
				if (text2 == "\n")
				{
					string[] array2 = array;
					int num3 = num++;
					array2[num3] += text2;
					flag = true;
					if (num >= maxLines)
					{
						break;
					}
					list2.RemoveAt(0);
				}
				else if (flag)
				{
					if (font.MeasureString(text2).X > (float)maxWidth)
					{
						string str2 = text2[0].ToString() ?? "";
						int num4 = 1;
						while (font.MeasureString(str2 + text2[num4].ToString() + "-").X <= (float)maxWidth)
						{
							str2 += text2[num4++].ToString();
						}
						str2 += "-";
						array[num++] = str2 + " ";
						if (num >= maxLines)
						{
							break;
						}
						list2.RemoveAt(0);
						list2.Insert(0, text2.Substring(num4));
					}
					else
					{
						string[] array3 = array;
						int num5 = num;
						array3[num5] = array3[num5] + text2 + str;
						flag = false;
						list2.RemoveAt(0);
					}
				}
				else if (font.MeasureString(array[num] + text2).X > (float)maxWidth)
				{
					num++;
					if (num >= maxLines)
					{
						break;
					}
					flag = true;
				}
				else
				{
					string[] array4 = array;
					int num6 = num;
					array4[num6] = array4[num6] + text2 + str;
					flag = false;
					list2.RemoveAt(0);
				}
			}
			lineAmount = Math.Min(num + 1, maxLines);
			return array;
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00429CD7 File Offset: 0x00427ED7
		public static Rectangle CenteredRectangle(Vector2 center, Vector2 size)
		{
			return new Rectangle((int)(center.X - size.X / 2f), (int)(center.Y - size.Y / 2f), (int)size.X, (int)size.Y);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00429D14 File Offset: 0x00427F14
		public static Rectangle CenteredRectangle(Point center, Point size)
		{
			return new Rectangle(center.X - size.X / 2, center.Y - size.Y / 2, size.X, size.Y);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00429D48 File Offset: 0x00427F48
		public static Rectangle Including(this Rectangle rect, Point point)
		{
			int num = Math.Min(rect.Left, point.X);
			int num2 = Math.Max(rect.Right, point.X);
			int num3 = Math.Min(rect.Top, point.Y);
			int num4 = Math.Max(rect.Bottom, point.Y);
			return new Rectangle(num, num3, num2 - num, num4 - num3);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00429DB0 File Offset: 0x00427FB0
		public static Vector2 Vector2FromElipse(Vector2 angleVector, Vector2 elipseSizes)
		{
			if (elipseSizes == Vector2.Zero)
			{
				return Vector2.Zero;
			}
			if (angleVector == Vector2.Zero)
			{
				return Vector2.Zero;
			}
			angleVector.Normalize();
			Vector2 value = Vector2.Normalize(elipseSizes);
			value = Vector2.One / value;
			angleVector *= value;
			angleVector.Normalize();
			return angleVector * elipseSizes / 2f;
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00429E1E File Offset: 0x0042801E
		public static bool FloatIntersect(float r1StartX, float r1StartY, float r1Width, float r1Height, float r2StartX, float r2StartY, float r2Width, float r2Height)
		{
			return r1StartX <= r2StartX + r2Width && r1StartY <= r2StartY + r2Height && r1StartX + r1Width >= r2StartX && r1StartY + r1Height >= r2StartY;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00429E1E File Offset: 0x0042801E
		public static bool DoubleIntersect(double r1StartX, double r1StartY, double r1Width, double r1Height, double r2StartX, double r2StartY, double r2Width, double r2Height)
		{
			return r1StartX <= r2StartX + r2Width && r1StartY <= r2StartY + r2Height && r1StartX + r1Width >= r2StartX && r1StartY + r1Height >= r2StartY;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00429E44 File Offset: 0x00428044
		public static bool LineSegmentsIntersect(Vector2D start1, Vector2D end1, Vector2D start2, Vector2D end2)
		{
			Vector2D vector2D = end1 - start1;
			Vector2D vector2D2 = end2 - start2;
			double num = Vector2D.Cross(vector2D, vector2D2);
			if (num == 0.0)
			{
				return false;
			}
			Vector2D vector2D3 = start2 - start1;
			double num2 = Vector2D.Cross(vector2D3, vector2D) / num;
			double num3 = Vector2D.Cross(vector2D3, vector2D) / num;
			double num4 = Vector2D.Cross(vector2D3, vector2D) / num;
			return 0.0 <= num3 && num3 <= 1.0 && 0.0 <= num4 && num4 <= 1.0;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00429ED4 File Offset: 0x004280D4
		public static long CoinsCount(Item[] inv, params int[] ignoreSlots)
		{
			long num = 0L;
			for (int i = 0; i < inv.Length; i++)
			{
				if (Array.IndexOf<int>(ignoreSlots, i) < 0)
				{
					switch (inv[i].type)
					{
					case 71:
						num += (long)inv[i].stack;
						break;
					case 72:
						num += (long)inv[i].stack * 100L;
						break;
					case 73:
						num += (long)inv[i].stack * 10000L;
						break;
					case 74:
						num += (long)inv[i].stack * 1000000L;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00429F6C File Offset: 0x0042816C
		public static int[] CoinsSplit(long count)
		{
			int[] array = new int[4];
			long num = 0L;
			long num2 = 1000000L;
			for (int i = 3; i >= 0; i--)
			{
				array[i] = (int)((count - num) / num2);
				num += (long)array[i] * num2;
				num2 /= 100L;
			}
			return array;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00429FB0 File Offset: 0x004281B0
		public static long CoinsCombineStacks(params long[] coinCounts)
		{
			long num = 0L;
			foreach (long num2 in coinCounts)
			{
				num += num2;
			}
			return num;
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00429FDC File Offset: 0x004281DC
		public static void PoofOfSmoke(Vector2 position)
		{
			int num = Main.rand.Next(3, 7);
			for (int i = 0; i < num; i++)
			{
				int num2 = Gore.NewGore(position, (Main.rand.NextFloat() * 6.2831855f).ToRotationVector2() * new Vector2(2f, 0.7f) * 0.7f, Main.rand.Next(11, 14), 1f);
				Main.gore[num2].scale = 0.7f;
				Main.gore[num2].velocity *= 0.5f;
			}
			for (int j = 0; j < 10; j++)
			{
				Dust dust = Main.dust[Dust.NewDust(position, 14, 14, 16, 0f, 0f, 100, default(Color), 1.5f)];
				dust.position += new Vector2(5f);
				dust.velocity = (Main.rand.NextFloat() * 6.2831855f).ToRotationVector2() * new Vector2(2f, 0.7f) * 0.7f * (0.5f + 0.5f * Main.rand.NextFloat());
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x0042A12D File Offset: 0x0042832D
		public static Vector2 ToScreenPosition(this Vector2 worldPosition)
		{
			return Vector2.Transform(worldPosition - Main.screenPosition, Main.GameViewMatrix.TransformationMatrix) / Main.UIScale;
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x0042A153 File Offset: 0x00428353
		public static Vector2 ScreenToWorldPosition(this Vector2 screenPosition)
		{
			return Vector2.Transform(screenPosition * Main.UIScale, Matrix.Invert(Main.GameViewMatrix.TransformationMatrix)) + Main.screenPosition;
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x0042A180 File Offset: 0x00428380
		public static string PrettifyPercentDisplay(float percent, string originalFormat)
		{
			return percent.ToString(originalFormat, CultureInfo.InvariantCulture).TrimEnd(new char[]
			{
				'0',
				'%',
				' '
			}).TrimEnd(new char[]
			{
				'.',
				' '
			}).TrimStart(new char[]
			{
				'0',
				' '
			}) + "%";
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x0042A1E4 File Offset: 0x004283E4
		public static void TrimTextIfNeeded(ref string text, DynamicSpriteFont font, float scale, float maxWidth)
		{
			bool flag = false;
			Vector2 vector = font.MeasureString(text) * scale;
			while (vector.X > maxWidth)
			{
				text = Utils.TrimLastCharacter(text);
				flag = true;
				vector = font.MeasureString(text) * scale;
			}
			if (flag)
			{
				text = Utils.TrimLastCharacter(text) + "…";
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x0042A240 File Offset: 0x00428440
		public static string FormatWith(string original, object obj)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
			return Utils._substitutionRegex.Replace(original, delegate(Match match)
			{
				if (match.Groups[1].Length != 0)
				{
					return "";
				}
				string name = match.Groups[2].ToString();
				PropertyDescriptor propertyDescriptor = properties.Find(name, false);
				if (propertyDescriptor == null)
				{
					return "";
				}
				return (propertyDescriptor.GetValue(obj) ?? "").ToString();
			});
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x0042A288 File Offset: 0x00428488
		public static bool TryCreatingDirectory(string folderPath)
		{
			if (Directory.Exists(folderPath))
			{
				return true;
			}
			bool result;
			try
			{
				Directory.CreateDirectory(folderPath);
				result = true;
			}
			catch (Exception exception)
			{
				FancyErrorPrinter.ShowDirectoryCreationFailError(exception, folderPath);
				result = false;
			}
			return result;
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0042A2C8 File Offset: 0x004284C8
		public static void OpenFolder(string folderPath)
		{
			if (!Utils.TryCreatingDirectory(folderPath))
			{
				return;
			}
			if (Platform.IsLinux)
			{
				Process.Start(new ProcessStartInfo(folderPath)
				{
					FileName = "open-folder",
					Arguments = folderPath,
					UseShellExecute = true,
					CreateNoWindow = true
				});
				return;
			}
			Process.Start(folderPath);
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0042A319 File Offset: 0x00428519
		public static TimeSpan SWTicksToTimeSpan(long swTicks)
		{
			return new TimeSpan((long)((double)swTicks * 10000000.0 / (double)Stopwatch.Frequency));
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x0042A334 File Offset: 0x00428534
		public static long TimeSpanToSWTicks(TimeSpan timeSpan)
		{
			return timeSpan.Ticks * Stopwatch.Frequency / 10000000L;
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x0042A34C File Offset: 0x0042854C
		public static byte[] ToByteArray(this string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0042A379 File Offset: 0x00428579
		public static float NextFloat(this UnifiedRandom r)
		{
			return (float)r.NextDouble();
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x0042A382 File Offset: 0x00428582
		public static float NextFloatDirection(this UnifiedRandom r)
		{
			return (float)r.NextDouble() * 2f - 1f;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x0042A397 File Offset: 0x00428597
		public static float NextFloat(this UnifiedRandom random, FloatRange range)
		{
			return random.NextFloat() * (range.Maximum - range.Minimum) + range.Minimum;
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0042A3B4 File Offset: 0x004285B4
		public static T NextFromList<T>(this UnifiedRandom random, params T[] objs)
		{
			return objs[random.Next(objs.Length)];
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0042A3C8 File Offset: 0x004285C8
		public static bool JustBecameTrue(bool state, ref bool releasedStateHolder)
		{
			bool result = false;
			if (state)
			{
				if (releasedStateHolder)
				{
					result = true;
				}
				releasedStateHolder = false;
			}
			else
			{
				releasedStateHolder = true;
			}
			return result;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0042A3E9 File Offset: 0x004285E9
		public static T NextFromCollection<T>(this UnifiedRandom random, List<T> objs)
		{
			return objs[random.Next(objs.Count)];
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0042A3FD File Offset: 0x004285FD
		public static int Next(this UnifiedRandom random, IntRange range)
		{
			return random.Next(range.Minimum, range.Maximum + 1);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0042A413 File Offset: 0x00428613
		public static Point NextFromRectangle(this UnifiedRandom r, Rectangle rect)
		{
			return new Point(r.Next(rect.Left, rect.Right), r.Next(rect.Top, rect.Bottom));
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0042A442 File Offset: 0x00428642
		public static Vector2 NextVector2Square(this UnifiedRandom r, float min, float max)
		{
			return new Vector2((max - min) * (float)r.NextDouble() + min, (max - min) * (float)r.NextDouble() + min);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0042A463 File Offset: 0x00428663
		public static Vector2 NextVector2FromRectangle(this UnifiedRandom r, Rectangle rect)
		{
			return new Vector2((float)rect.X + r.NextFloat() * (float)rect.Width, (float)rect.Y + r.NextFloat() * (float)rect.Height);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0042A496 File Offset: 0x00428696
		public static Vector2 NextVector2Unit(this UnifiedRandom r, float startRotation = 0f, float rotationRange = 6.2831855f)
		{
			return (startRotation + rotationRange * r.NextFloat()).ToRotationVector2();
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0042A4A7 File Offset: 0x004286A7
		public static Vector2 NextVector2Circular(this UnifiedRandom r, float circleHalfWidth, float circleHalfHeight)
		{
			return r.NextVector2Unit(0f, 6.2831855f) * new Vector2(circleHalfWidth, circleHalfHeight) * r.NextFloat();
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0042A4D0 File Offset: 0x004286D0
		public static Vector2 NextVector2CircularEdge(this UnifiedRandom r, float circleHalfWidth, float circleHalfHeight)
		{
			return r.NextVector2Unit(0f, 6.2831855f) * new Vector2(circleHalfWidth, circleHalfHeight);
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0042A4EE File Offset: 0x004286EE
		public static Vector2D NextVector2DSquare(this UnifiedRandom r, double min, double max)
		{
			return new Vector2D((max - min) * r.NextDouble() + min, (max - min) * r.NextDouble() + min);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0042A50D File Offset: 0x0042870D
		public static Vector2D NextVector2DFromRectangle(this UnifiedRandom r, Rectangle rect)
		{
			return new Vector2D((double)rect.X + r.NextDouble() * (double)rect.Width, (double)rect.Y + r.NextDouble() * (double)rect.Height);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0042A540 File Offset: 0x00428740
		public static Vector2D NextVector2DUnit(this UnifiedRandom r, double startRotation = 0.0, double rotationRange = 6.2831854820251465)
		{
			return (startRotation + rotationRange * r.NextDouble()).ToRotationVector2D();
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0042A551 File Offset: 0x00428751
		public static Vector2D NextVector2DCircular(this UnifiedRandom r, double circleHalfWidth, double circleHalfHeight)
		{
			return r.NextVector2DUnit(0.0, 6.2831854820251465) * new Vector2D(circleHalfWidth, circleHalfHeight) * r.NextDouble();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0042A582 File Offset: 0x00428782
		public static Vector2D NextVector2DCircularEdge(this UnifiedRandom r, double circleHalfWidth, double circleHalfHeight)
		{
			return r.NextVector2DUnit(0.0, 6.2831854820251465) * new Vector2D(circleHalfWidth, circleHalfHeight);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x0042A5A8 File Offset: 0x004287A8
		public static int Width(this Asset<Texture2D> asset)
		{
			if (!asset.IsLoaded)
			{
				return 0;
			}
			return asset.Value.Width;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0042A5BF File Offset: 0x004287BF
		public static int Height(this Asset<Texture2D> asset)
		{
			if (!asset.IsLoaded)
			{
				return 0;
			}
			return asset.Value.Height;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0042A5D6 File Offset: 0x004287D6
		public static Rectangle Frame(this Asset<Texture2D> tex, int horizontalFrames = 1, int verticalFrames = 1, int frameX = 0, int frameY = 0, int sizeOffsetX = 0, int sizeOffsetY = 0)
		{
			if (!tex.IsLoaded)
			{
				return Rectangle.Empty;
			}
			return tex.Value.Frame(horizontalFrames, verticalFrames, frameX, frameY, sizeOffsetX, sizeOffsetY);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x0042A5FA File Offset: 0x004287FA
		public static Rectangle OffsetSize(this Rectangle rect, int xSize, int ySize)
		{
			rect.Width += xSize;
			rect.Height += ySize;
			return rect;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x0042A615 File Offset: 0x00428815
		public static Vector2 Size(this Asset<Texture2D> tex)
		{
			if (!tex.IsLoaded)
			{
				return Vector2.Zero;
			}
			return tex.Value.Size();
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0042A630 File Offset: 0x00428830
		public static Rectangle Frame(this Texture2D tex, int horizontalFrames = 1, int verticalFrames = 1, int frameX = 0, int frameY = 0, int sizeOffsetX = 0, int sizeOffsetY = 0)
		{
			int num = tex.Width / horizontalFrames;
			int num2 = tex.Height / verticalFrames;
			return new Rectangle(num * frameX, num2 * frameY, num + sizeOffsetX, num2 + sizeOffsetY);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0042A663 File Offset: 0x00428863
		public static Vector2 OriginFlip(this Rectangle rect, Vector2 origin, SpriteEffects effects)
		{
			if ((effects & SpriteEffects.FlipHorizontally) != SpriteEffects.None)
			{
				origin.X = (float)rect.Width - origin.X;
			}
			if ((effects & SpriteEffects.FlipVertically) != SpriteEffects.None)
			{
				origin.Y = (float)rect.Height - origin.Y;
			}
			return origin;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0042A69A File Offset: 0x0042889A
		public static Vector2 Size(this Texture2D tex)
		{
			return new Vector2((float)tex.Width, (float)tex.Height);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0042A6AF File Offset: 0x004288AF
		public static void WriteRGB(this BinaryWriter bb, Color c)
		{
			bb.Write(c.R);
			bb.Write(c.G);
			bb.Write(c.B);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0042A6D8 File Offset: 0x004288D8
		public static void WriteVector2(this BinaryWriter bb, Vector2 v)
		{
			bb.Write(v.X);
			bb.Write(v.Y);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0042A6F4 File Offset: 0x004288F4
		public static void WritePackedVector2(this BinaryWriter bb, Vector2 v)
		{
			HalfVector2 halfVector = new HalfVector2(v.X, v.Y);
			bb.Write(halfVector.PackedValue);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0042A721 File Offset: 0x00428921
		public static Color ReadRGB(this BinaryReader bb)
		{
			return new Color((int)bb.ReadByte(), (int)bb.ReadByte(), (int)bb.ReadByte());
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0042A73A File Offset: 0x0042893A
		public static Vector2 ReadVector2(this BinaryReader bb)
		{
			return new Vector2(bb.ReadSingle(), bb.ReadSingle());
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0042A750 File Offset: 0x00428950
		public static Vector2 ReadPackedVector2(this BinaryReader bb)
		{
			HalfVector2 halfVector = default(HalfVector2);
			halfVector.PackedValue = bb.ReadUInt32();
			return halfVector.ToVector2();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0042A77C File Offset: 0x0042897C
		public static void Write7BitEncodedInt(this BinaryWriter writer, int value)
		{
			uint num;
			for (num = (uint)value; num > 127U; num >>= 7)
			{
				writer.Write((byte)(num | 4294967168U));
			}
			writer.Write((byte)num);
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0042A7AC File Offset: 0x004289AC
		public static int Read7BitEncodedInt(this BinaryReader reader)
		{
			uint num = 0U;
			byte b;
			for (int i = 0; i < 28; i += 7)
			{
				b = reader.ReadByte();
				num |= (uint)((uint)(b & 127) << i);
				if (b <= 127)
				{
					return (int)num;
				}
			}
			b = reader.ReadByte();
			if (b > 15)
			{
				throw new FormatException("Bad 7bit encoded int");
			}
			return (int)(num | (uint)((uint)b << 28));
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0042A801 File Offset: 0x00428A01
		public static Vector2 Left(this Rectangle r)
		{
			return new Vector2((float)r.X, (float)(r.Y + r.Height / 2));
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0042A81F File Offset: 0x00428A1F
		public static Vector2 Right(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width), (float)(r.Y + r.Height / 2));
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0042A844 File Offset: 0x00428A44
		public static Vector2 Top(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width / 2), (float)r.Y);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0042A862 File Offset: 0x00428A62
		public static Vector2 Bottom(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width / 2), (float)(r.Y + r.Height));
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0042A887 File Offset: 0x00428A87
		public static Vector2 TopLeft(this Rectangle r)
		{
			return new Vector2((float)r.X, (float)r.Y);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0042A89C File Offset: 0x00428A9C
		public static Vector2 TopRight(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width), (float)r.Y);
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0042A8B8 File Offset: 0x00428AB8
		public static Vector2 BottomLeft(this Rectangle r)
		{
			return new Vector2((float)r.X, (float)(r.Y + r.Height));
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0042A8D4 File Offset: 0x00428AD4
		public static Vector2 BottomRight(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width), (float)(r.Y + r.Height));
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0042A8F7 File Offset: 0x00428AF7
		public static Vector2D TopLeftDouble(this Rectangle r)
		{
			return new Vector2D((double)r.X, (double)r.Y);
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0042A90C File Offset: 0x00428B0C
		public static Vector2D TopRightDouble(this Rectangle r)
		{
			return new Vector2D((double)(r.X + r.Width), (double)r.Y);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0042A928 File Offset: 0x00428B28
		public static Vector2D BottomLeftDouble(this Rectangle r)
		{
			return new Vector2D((double)r.X, (double)(r.Y + r.Height));
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0042A944 File Offset: 0x00428B44
		public static Vector2D BottomRightDouble(this Rectangle r)
		{
			return new Vector2D((double)(r.X + r.Width), (double)(r.Y + r.Height));
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0042A967 File Offset: 0x00428B67
		public static Vector2 Center(this Rectangle r)
		{
			return new Vector2((float)(r.X + r.Width / 2), (float)(r.Y + r.Height / 2));
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0042A98E File Offset: 0x00428B8E
		public static Vector2 Size(this Rectangle r)
		{
			return new Vector2((float)r.Width, (float)r.Height);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0042A9A4 File Offset: 0x00428BA4
		public static float Distance(this Rectangle r, Vector2 point)
		{
			if (Utils.FloatIntersect((float)r.Left, (float)r.Top, (float)r.Width, (float)r.Height, point.X, point.Y, 0f, 0f))
			{
				return 0f;
			}
			if (point.X >= (float)r.Left && point.X <= (float)r.Right)
			{
				if (point.Y < (float)r.Top)
				{
					return (float)r.Top - point.Y;
				}
				return point.Y - (float)r.Bottom;
			}
			else if (point.Y >= (float)r.Top && point.Y <= (float)r.Bottom)
			{
				if (point.X < (float)r.Left)
				{
					return (float)r.Left - point.X;
				}
				return point.X - (float)r.Right;
			}
			else if (point.X < (float)r.Left)
			{
				if (point.Y < (float)r.Top)
				{
					return Vector2.Distance(point, r.TopLeft());
				}
				return Vector2.Distance(point, r.BottomLeft());
			}
			else
			{
				if (point.Y < (float)r.Top)
				{
					return Vector2.Distance(point, r.TopRight());
				}
				return Vector2.Distance(point, r.BottomRight());
			}
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0042AAF8 File Offset: 0x00428CF8
		public static double Distance(this Rectangle r, Vector2D point)
		{
			if (Utils.DoubleIntersect((double)r.Left, (double)r.Top, (double)r.Width, (double)r.Height, point.X, point.Y, 0.0, 0.0))
			{
				return 0.0;
			}
			if (point.X >= (double)r.Left && point.X <= (double)r.Right)
			{
				if (point.Y < (double)r.Top)
				{
					return (double)r.Top - point.Y;
				}
				return point.Y - (double)r.Bottom;
			}
			else if (point.Y >= (double)r.Top && point.Y <= (double)r.Bottom)
			{
				if (point.X < (double)r.Left)
				{
					return (double)r.Left - point.X;
				}
				return point.X - (double)r.Right;
			}
			else if (point.X < (double)r.Left)
			{
				if (point.Y < (double)r.Top)
				{
					return Vector2D.Distance(point, r.TopLeftDouble());
				}
				return Vector2D.Distance(point, r.BottomLeftDouble());
			}
			else
			{
				if (point.Y < (double)r.Top)
				{
					return Vector2D.Distance(point, r.TopRightDouble());
				}
				return Vector2D.Distance(point, r.BottomRightDouble());
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0042AC58 File Offset: 0x00428E58
		public static Vector2 ClosestPointInRect(this Rectangle r, Vector2 point)
		{
			Vector2 vector = point;
			if (vector.X < (float)r.Left)
			{
				vector.X = (float)r.Left;
			}
			if (vector.X > (float)r.Right)
			{
				vector.X = (float)r.Right;
			}
			if (vector.Y < (float)r.Top)
			{
				vector.Y = (float)r.Top;
			}
			if (vector.Y > (float)r.Bottom)
			{
				vector.Y = (float)r.Bottom;
			}
			return vector;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0042ACE4 File Offset: 0x00428EE4
		public static Rectangle Modified(this Rectangle r, int x, int y, int w, int h)
		{
			return new Rectangle(r.X + x, r.Y + y, r.Width + w, r.Height + h);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0042AD0C File Offset: 0x00428F0C
		public static bool IntersectsConeFastInaccurate(this Rectangle targetRect, Vector2 coneCenter, float coneLength, float coneRotation, float maximumAngle)
		{
			Vector2 point = coneCenter + coneRotation.ToRotationVector2() * coneLength;
			Vector2 spinningpoint = targetRect.ClosestPointInRect(point) - coneCenter;
			float num = spinningpoint.RotatedBy((double)(-(double)coneRotation), default(Vector2)).ToRotation();
			return num >= -maximumAngle && num <= maximumAngle && spinningpoint.Length() < coneLength;
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0042AD6C File Offset: 0x00428F6C
		public static bool IntersectsConeSlowMoreAccurate(this Rectangle targetRect, Vector2 coneCenter, float coneLength, float coneRotation, float maximumAngle)
		{
			Vector2 point = coneCenter + coneRotation.ToRotationVector2() * coneLength;
			return Utils.DoesFitInCone(targetRect.ClosestPointInRect(point), coneCenter, coneLength, coneRotation, maximumAngle) || Utils.DoesFitInCone(targetRect.TopLeft(), coneCenter, coneLength, coneRotation, maximumAngle) || Utils.DoesFitInCone(targetRect.TopRight(), coneCenter, coneLength, coneRotation, maximumAngle) || Utils.DoesFitInCone(targetRect.BottomLeft(), coneCenter, coneLength, coneRotation, maximumAngle) || Utils.DoesFitInCone(targetRect.BottomRight(), coneCenter, coneLength, coneRotation, maximumAngle);
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0042ADF4 File Offset: 0x00428FF4
		public static bool DoesFitInCone(Vector2 point, Vector2 coneCenter, float coneLength, float coneRotation, float maximumAngle)
		{
			Vector2 spinningpoint = point - coneCenter;
			float num = spinningpoint.RotatedBy((double)(-(double)coneRotation), default(Vector2)).ToRotation();
			return num >= -maximumAngle && num <= maximumAngle && spinningpoint.Length() < coneLength;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0042AE38 File Offset: 0x00429038
		public static float ToRotation(this Vector2 v)
		{
			return (float)Math.Atan2((double)v.Y, (double)v.X);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0042AE4E File Offset: 0x0042904E
		public static double ToRotation(this Vector2D v)
		{
			return Math.Atan2(v.Y, v.X);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0042AE61 File Offset: 0x00429061
		public static Vector2 ToRotationVector2(this float f)
		{
			return new Vector2((float)Math.Cos((double)f), (float)Math.Sin((double)f));
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0042AE78 File Offset: 0x00429078
		public static Vector2D ToRotationVector2D(this double f)
		{
			return new Vector2D(Math.Cos(f), Math.Sin(f));
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0042AE8C File Offset: 0x0042908C
		public static Vector2 RotatedBy(this Vector2 spinningpoint, double radians, Vector2 center = default(Vector2))
		{
			float num = (float)Math.Cos(radians);
			float num2 = (float)Math.Sin(radians);
			Vector2 vector = spinningpoint - center;
			Vector2 result = center;
			result.X += vector.X * num - vector.Y * num2;
			result.Y += vector.X * num2 + vector.Y * num;
			return result;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0042AEEC File Offset: 0x004290EC
		public static Vector2D RotatedBy(this Vector2D spinningpoint, double radians, Vector2D center = default(Vector2D))
		{
			double num = Math.Cos(radians);
			double num2 = Math.Sin(radians);
			Vector2D vector2D = spinningpoint - center;
			Vector2D result = center;
			result.X += vector2D.X * num - vector2D.Y * num2;
			result.Y += vector2D.X * num2 + vector2D.Y * num;
			return result;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0042AF4C File Offset: 0x0042914C
		public static Vector2 RotatedByRandom(this Vector2 spinninpoint, double maxRadians)
		{
			return spinninpoint.RotatedBy(Main.rand.NextDouble() * maxRadians - Main.rand.NextDouble() * maxRadians, default(Vector2));
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0042AF81 File Offset: 0x00429181
		public static Vector2 Floor(this Vector2 vec)
		{
			vec.X = (float)((int)vec.X);
			vec.Y = (float)((int)vec.Y);
			return vec;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0042AFA2 File Offset: 0x004291A2
		public static bool HasNaNs(this Vector2 vec)
		{
			return float.IsNaN(vec.X) || float.IsNaN(vec.Y);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0042AFBE File Offset: 0x004291BE
		public static bool Between(this Vector2 vec, Vector2 minimum, Vector2 maximum)
		{
			return vec.X >= minimum.X && vec.X <= maximum.X && vec.Y >= minimum.Y && vec.Y <= maximum.Y;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0042AFFD File Offset: 0x004291FD
		public static Vector2 ScaledBy(this Vector2 vec, Vector2 other)
		{
			return Vector2.Multiply(vec, other);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0042B006 File Offset: 0x00429206
		public static Vector2 ScaledBy(this Vector2 vec, float scaleX, float scaleY)
		{
			return Vector2.Multiply(vec, new Vector2(scaleX, scaleY));
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0042B015 File Offset: 0x00429215
		public static Vector2 ToVector2(this Point p)
		{
			return new Vector2((float)p.X, (float)p.Y);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0042B02A File Offset: 0x0042922A
		public static Vector2 ToVector2(this Point16 p)
		{
			return new Vector2((float)p.X, (float)p.Y);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0042B03F File Offset: 0x0042923F
		public static Vector3 ToVector3(this Vector2 v)
		{
			return new Vector3(v.X, v.Y, 0f);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0042B057 File Offset: 0x00429257
		public static Vector2D ToVector2D(this Point p)
		{
			return new Vector2D((double)p.X, (double)p.Y);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0042B06C File Offset: 0x0042926C
		public static Vector2D ToVector2D(this Point16 p)
		{
			return new Vector2D((double)p.X, (double)p.Y);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0042B081 File Offset: 0x00429281
		public static Vector2 ToWorldCoordinates(this Point p, float autoAddX = 8f, float autoAddY = 8f)
		{
			return p.ToVector2() * 16f + new Vector2(autoAddX, autoAddY);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0042B09F File Offset: 0x0042929F
		public static Vector2 ToWorldCoordinates(this Point16 p, float autoAddX = 8f, float autoAddY = 8f)
		{
			return p.ToVector2() * 16f + new Vector2(autoAddX, autoAddY);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0042B0C0 File Offset: 0x004292C0
		public static Vector2 MoveTowards(this Vector2 currentPosition, Vector2 targetPosition, float maxAmountAllowedToMove)
		{
			Vector2 v = targetPosition - currentPosition;
			if (v.Length() < maxAmountAllowedToMove)
			{
				return targetPosition;
			}
			return currentPosition + v.SafeNormalize(Vector2.Zero) * maxAmountAllowedToMove;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0042B0F8 File Offset: 0x004292F8
		public static float MoveTowards(float original, float target, float amount)
		{
			if (original == target)
			{
				return target;
			}
			int num = Math.Sign(target - original);
			float num2 = original + amount * (float)num;
			if (Math.Sign(target - num2) != num)
			{
				return target;
			}
			return num2;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0042B129 File Offset: 0x00429329
		public static Point16 ToTileCoordinates16(this Vector2 vec)
		{
			return new Point16((int)vec.X >> 4, (int)vec.Y >> 4);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0042B142 File Offset: 0x00429342
		public static Point16 ToTileCoordinates16(this Vector2D vec)
		{
			return new Point16((int)vec.X >> 4, (int)vec.Y >> 4);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0042B15B File Offset: 0x0042935B
		public static Point ToTileCoordinates(this Vector2 vec)
		{
			return new Point((int)vec.X >> 4, (int)vec.Y >> 4);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0042B174 File Offset: 0x00429374
		public static Point ToTileCoordinates(this Vector2D vec)
		{
			return new Point((int)vec.X >> 4, (int)vec.Y >> 4);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0042B18D File Offset: 0x0042938D
		public static Point ToPoint(this Vector2 v)
		{
			return new Point((int)v.X, (int)v.Y);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0042B1A2 File Offset: 0x004293A2
		public static Point ToPoint(this Vector2D v)
		{
			return new Point((int)v.X, (int)v.Y);
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0042B1B7 File Offset: 0x004293B7
		public static Vector2 ToVector2(this Vector2D v)
		{
			return new Vector2((float)v.X, (float)v.Y);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0042B1CC File Offset: 0x004293CC
		public static Vector2D ToVector2D(this Vector2 v)
		{
			return new Vector2D((double)v.X, (double)v.Y);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0042B1E1 File Offset: 0x004293E1
		public static Vector2 SafeNormalize(this Vector2 v, Vector2 defaultValue)
		{
			if (v == Vector2.Zero || v.HasNaNs())
			{
				return defaultValue;
			}
			return Vector2.Normalize(v);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0042B200 File Offset: 0x00429400
		public static Vector2D SafeNormalize(this Vector2D v, Vector2D defaultValue)
		{
			if (v == Vector2D.Zero)
			{
				return defaultValue;
			}
			return Vector2D.Normalize(v);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0042B217 File Offset: 0x00429417
		public static Point ClampedInWorld(this Point p, int fluff = 0)
		{
			return new Point(Utils.Clamp<int>(p.X, fluff, Main.maxTilesX - fluff - 1), Utils.Clamp<int>(p.Y, fluff, Main.maxTilesX - fluff - 1));
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0042B248 File Offset: 0x00429448
		public static Vector2 ClosestPointOnLine(this Vector2 P, Vector2 A, Vector2 B)
		{
			Vector2 value = P - A;
			Vector2 vector = B - A;
			float num = vector.LengthSquared();
			float num2 = Vector2.Dot(value, vector) / num;
			if (num2 < 0f)
			{
				return A;
			}
			if (num2 > 1f)
			{
				return B;
			}
			return A + vector * num2;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0042B298 File Offset: 0x00429498
		public static Vector2D ClosestPointOnLine(this Vector2D P, Vector2D A, Vector2D B)
		{
			Vector2D vector2D = P - A;
			Vector2D vector2D2 = B - A;
			double num = vector2D2.LengthSquared();
			double num2 = Vector2D.Dot(vector2D, vector2D2) / num;
			if (num2 < 0.0)
			{
				return A;
			}
			if (num2 > 1.0)
			{
				return B;
			}
			return A + vector2D2 * num2;
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0042B2F0 File Offset: 0x004294F0
		public static bool RectangleLineCollision(Vector2 rectTopLeft, Vector2 rectBottomRight, Vector2 lineStart, Vector2 lineEnd)
		{
			if (lineStart.Between(rectTopLeft, rectBottomRight) || lineEnd.Between(rectTopLeft, rectBottomRight))
			{
				return true;
			}
			Vector2 p = new Vector2(rectBottomRight.X, rectTopLeft.Y);
			Vector2 vector = new Vector2(rectTopLeft.X, rectBottomRight.Y);
			Vector2[] array = new Vector2[]
			{
				rectTopLeft.ClosestPointOnLine(lineStart, lineEnd),
				p.ClosestPointOnLine(lineStart, lineEnd),
				vector.ClosestPointOnLine(lineStart, lineEnd),
				rectBottomRight.ClosestPointOnLine(lineStart, lineEnd)
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[0].Between(rectTopLeft, vector))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0042B3A0 File Offset: 0x004295A0
		public static Vector2 RotateRandom(this Vector2 spinninpoint, double maxRadians)
		{
			return spinninpoint.RotatedBy(Main.rand.NextDouble() * maxRadians - Main.rand.NextDouble() * maxRadians, default(Vector2));
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0042B3D5 File Offset: 0x004295D5
		public static float AngleTo(this Vector2 Origin, Vector2 Target)
		{
			return (float)Math.Atan2((double)(Target.Y - Origin.Y), (double)(Target.X - Origin.X));
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0042B3F9 File Offset: 0x004295F9
		public static float AngleFrom(this Vector2 Origin, Vector2 Target)
		{
			return (float)Math.Atan2((double)(Origin.Y - Target.Y), (double)(Origin.X - Target.X));
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0042B420 File Offset: 0x00429620
		public static Vector2 rotateTowards(Vector2 currentPosition, Vector2 currentVelocity, Vector2 targetPosition, float maxChange)
		{
			float scaleFactor = currentVelocity.Length();
			float targetAngle = currentPosition.AngleTo(targetPosition);
			return currentVelocity.ToRotation().AngleTowards(targetAngle, maxChange).ToRotationVector2() * scaleFactor;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0042B455 File Offset: 0x00429655
		public static float Distance(this Vector2 Origin, Vector2 Target)
		{
			return Vector2.Distance(Origin, Target);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0042B45E File Offset: 0x0042965E
		public static double Distance(this Vector2D Origin, Vector2D Target)
		{
			return Vector2D.Distance(Origin, Target);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0042B467 File Offset: 0x00429667
		public static float DistanceSQ(this Vector2 Origin, Vector2 Target)
		{
			return Vector2.DistanceSquared(Origin, Target);
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0042B470 File Offset: 0x00429670
		public static Vector2 DirectionTo(this Vector2 Origin, Vector2 Target)
		{
			return Vector2.Normalize(Target - Origin);
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0042B47E File Offset: 0x0042967E
		public static Vector2 DirectionFrom(this Vector2 Origin, Vector2 Target)
		{
			return Vector2.Normalize(Origin - Target);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0042B48C File Offset: 0x0042968C
		public static bool WithinRange(this Vector2 Origin, Vector2 Target, float MaxRange)
		{
			return Vector2.DistanceSquared(Origin, Target) <= MaxRange * MaxRange;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0042B49D File Offset: 0x0042969D
		public static Vector2 XY(this Vector4 vec)
		{
			return new Vector2(vec.X, vec.Y);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0042B4B0 File Offset: 0x004296B0
		public static Vector2 ZW(this Vector4 vec)
		{
			return new Vector2(vec.Z, vec.W);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x0042B4C3 File Offset: 0x004296C3
		public static Vector3 XZW(this Vector4 vec)
		{
			return new Vector3(vec.X, vec.Z, vec.W);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0042B4DC File Offset: 0x004296DC
		public static Vector3 YZW(this Vector4 vec)
		{
			return new Vector3(vec.Y, vec.Z, vec.W);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0042B4F8 File Offset: 0x004296F8
		public static Color MultiplyRGB(this Color firstColor, Color secondColor)
		{
			return new Color((int)((byte)((float)(firstColor.R * secondColor.R) / 255f)), (int)((byte)((float)(firstColor.G * secondColor.G) / 255f)), (int)((byte)((float)(firstColor.B * secondColor.B) / 255f)));
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0042B550 File Offset: 0x00429750
		public static Color MultiplyRGBA(this Color firstColor, Color secondColor)
		{
			return new Color((int)((byte)((float)(firstColor.R * secondColor.R) / 255f)), (int)((byte)((float)(firstColor.G * secondColor.G) / 255f)), (int)((byte)((float)(firstColor.B * secondColor.B) / 255f)), (int)((byte)((float)(firstColor.A * secondColor.A) / 255f)));
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0042B5C0 File Offset: 0x004297C0
		public static string Hex3(this Color color)
		{
			return (color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2")).ToLower();
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0042B614 File Offset: 0x00429814
		public static string Hex4(this Color color)
		{
			return (color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2") + color.A.ToString("X2")).ToLower();
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0042B67B File Offset: 0x0042987B
		public static int ToDirectionInt(this bool value)
		{
			if (!value)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0042B683 File Offset: 0x00429883
		public static int ToInt(this bool value)
		{
			if (!value)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0042B68B File Offset: 0x0042988B
		public static int ModulusPositive(this int myInteger, int modulusNumber)
		{
			return (myInteger % modulusNumber + modulusNumber) % modulusNumber;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0042B694 File Offset: 0x00429894
		public static float AngleLerp(this float curAngle, float targetAngle, float amount)
		{
			float angle;
			if (targetAngle < curAngle)
			{
				float num = targetAngle + 6.2831855f;
				angle = ((num - curAngle > curAngle - targetAngle) ? MathHelper.Lerp(curAngle, targetAngle, amount) : MathHelper.Lerp(curAngle, num, amount));
			}
			else
			{
				if (targetAngle <= curAngle)
				{
					return curAngle;
				}
				float num = targetAngle - 6.2831855f;
				angle = ((targetAngle - curAngle > curAngle - num) ? MathHelper.Lerp(curAngle, num, amount) : MathHelper.Lerp(curAngle, targetAngle, amount));
			}
			return MathHelper.WrapAngle(angle);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0042B6FC File Offset: 0x004298FC
		public static float AngleTowards(this float curAngle, float targetAngle, float maxChange)
		{
			curAngle = MathHelper.WrapAngle(curAngle);
			targetAngle = MathHelper.WrapAngle(targetAngle);
			if (curAngle < targetAngle)
			{
				if (targetAngle - curAngle > 3.1415927f)
				{
					curAngle += 6.2831855f;
				}
			}
			else if (curAngle - targetAngle > 3.1415927f)
			{
				curAngle -= 6.2831855f;
			}
			curAngle += MathHelper.Clamp(targetAngle - curAngle, -maxChange, maxChange);
			return MathHelper.WrapAngle(curAngle);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0042B75C File Offset: 0x0042995C
		public static float RotateUntil(this float curAngle, float targetAngle, float changePerTick)
		{
			curAngle = MathHelper.WrapAngle(curAngle);
			targetAngle = MathHelper.WrapAngle(targetAngle);
			if (curAngle < targetAngle)
			{
				if (targetAngle - curAngle > 3.1415927f)
				{
					curAngle += 6.2831855f;
				}
			}
			else if (curAngle - targetAngle > 3.1415927f)
			{
				curAngle -= 6.2831855f;
			}
			curAngle += changePerTick;
			curAngle = MathHelper.WrapAngle(curAngle);
			if (curAngle > targetAngle)
			{
				curAngle = targetAngle;
			}
			return curAngle;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0042B7BC File Offset: 0x004299BC
		public static bool deepCompare(this int[] firstArray, int[] secondArray)
		{
			if (firstArray == null && secondArray == null)
			{
				return true;
			}
			if (firstArray == null || secondArray == null)
			{
				return false;
			}
			if (firstArray.Length != secondArray.Length)
			{
				return false;
			}
			for (int i = 0; i < firstArray.Length; i++)
			{
				if (firstArray[i] != secondArray[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0042B7FC File Offset: 0x004299FC
		public static bool deepCompare(this Rectangle[,] firstArray, Rectangle[,] secondArray)
		{
			if (firstArray == null && secondArray == null)
			{
				return true;
			}
			if (firstArray == null || secondArray == null)
			{
				return false;
			}
			if (firstArray.Length != secondArray.Length)
			{
				return false;
			}
			if (firstArray.GetLength(0) != secondArray.GetLength(0))
			{
				return false;
			}
			if (firstArray.GetLength(1) != secondArray.GetLength(1))
			{
				return false;
			}
			for (int i = 0; i < firstArray.GetLength(0); i++)
			{
				for (int j = 0; j < firstArray.GetLength(1); j++)
				{
					if (firstArray[i, j] != secondArray[i, j])
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0042B88C File Offset: 0x00429A8C
		public static List<int> GetTrueIndexes(this bool[] array)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i])
				{
					list.Add(i);
				}
			}
			return list;
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0042B8BC File Offset: 0x00429ABC
		public static List<int> GetTrueIndexes(params bool[][] arrays)
		{
			List<int> list = new List<int>();
			foreach (bool[] array in arrays)
			{
				list.AddRange(array.GetTrueIndexes());
			}
			return list.Distinct<int>().ToList<int>();
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0042B8FC File Offset: 0x00429AFC
		public static int Count<T>(this T[] arr, T value)
		{
			int num = 0;
			foreach (T x in arr)
			{
				if (EqualityComparer<T>.Default.Equals(x, value))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0042B936 File Offset: 0x00429B36
		public static bool PressingShift(this KeyboardState kb)
		{
			return kb.IsKeyDown(Keys.LeftShift) || kb.IsKeyDown(Keys.RightShift);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0042B954 File Offset: 0x00429B54
		public static bool PressingControl(this KeyboardState kb)
		{
			return kb.IsKeyDown(Keys.LeftControl) || kb.IsKeyDown(Keys.RightControl);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0042B972 File Offset: 0x00429B72
		public static bool PressingAlt(this KeyboardState kb)
		{
			return kb.IsKeyDown(Keys.LeftAlt) || kb.IsKeyDown(Keys.RightAlt);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0042B990 File Offset: 0x00429B90
		public static R[] MapArray<T, R>(T[] array, Func<T, R> mapper)
		{
			R[] array2 = new R[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = mapper(array[i]);
			}
			return array2;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0042B9C9 File Offset: 0x00429BC9
		public static bool PlotLine(Point16 p0, Point16 p1, Utils.TileActionAttempt plot, bool jump = true)
		{
			return Utils.PlotLine((int)p0.X, (int)p0.Y, (int)p1.X, (int)p1.Y, plot, jump);
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0042B9EA File Offset: 0x00429BEA
		public static bool PlotLine(Point p0, Point p1, Utils.TileActionAttempt plot, bool jump = true)
		{
			return Utils.PlotLine(p0.X, p0.Y, p1.X, p1.Y, plot, jump);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0042BA0C File Offset: 0x00429C0C
		private static bool PlotLine(int x0, int y0, int x1, int y1, Utils.TileActionAttempt plot, bool jump = true)
		{
			if (x0 == x1 && y0 == y1)
			{
				return plot(x0, y0);
			}
			bool flag = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
			if (flag)
			{
				Utils.Swap<int>(ref x0, ref y0);
				Utils.Swap<int>(ref x1, ref y1);
			}
			int num = Math.Abs(x1 - x0);
			int num2 = Math.Abs(y1 - y0);
			int num3 = num / 2;
			int num4 = y0;
			int num5 = (x0 < x1) ? 1 : -1;
			int num6 = (y0 < y1) ? 1 : -1;
			for (int num7 = x0; num7 != x1; num7 += num5)
			{
				if (flag)
				{
					if (!plot(num4, num7))
					{
						return false;
					}
				}
				else if (!plot(num7, num4))
				{
					return false;
				}
				num3 -= num2;
				if (num3 < 0)
				{
					num4 += num6;
					if (!jump)
					{
						if (flag)
						{
							if (!plot(num4, num7))
							{
								return false;
							}
						}
						else if (!plot(num7, num4))
						{
							return false;
						}
					}
					num3 += num;
				}
			}
			return true;
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0042BAEB File Offset: 0x00429CEB
		public static int RandomNext(ref ulong seed, int bits)
		{
			seed = Utils.RandomNextSeed(seed);
			return (int)(seed >> 48 - bits);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0042BB01 File Offset: 0x00429D01
		public static ulong RandomNextSeed(ulong seed)
		{
			return seed * 25214903917UL + 11UL & 281474976710655UL;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0042BB1C File Offset: 0x00429D1C
		public static float RandomFloat(ref ulong seed)
		{
			return (float)Utils.RandomNext(ref seed, 24) / 16777216f;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0042BB30 File Offset: 0x00429D30
		public static int RandomInt(ref ulong seed, int max)
		{
			if ((max & -max) == max)
			{
				return (int)((long)max * (long)Utils.RandomNext(ref seed, 31) >> 31);
			}
			int num;
			int num2;
			do
			{
				num = Utils.RandomNext(ref seed, 31);
				num2 = num % max;
			}
			while (num - num2 + (max - 1) < 0);
			return num2;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0042BB6D File Offset: 0x00429D6D
		public static int RandomInt(ref ulong seed, int min, int max)
		{
			return Utils.RandomInt(ref seed, max - min) + min;
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0042BB7A File Offset: 0x00429D7A
		public static bool PlotTileLine(Vector2 start, Vector2 end, float width, Utils.TileActionAttempt plot)
		{
			return Utils.PlotTileLine(start.ToVector2D(), end.ToVector2D(), (double)width, plot);
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0042BB90 File Offset: 0x00429D90
		public static bool PlotTileLine(Vector2D start, Vector2D end, double width, Utils.TileActionAttempt plot)
		{
			double num = width / 2.0;
			Vector2D vector2D = end - start;
			Vector2D vector2D2 = vector2D / vector2D.Length();
			Vector2D vector2D3 = new Vector2D(-vector2D2.Y, vector2D2.X) * num;
			Point point = (start - vector2D3).ToTileCoordinates();
			Point point2 = (start + vector2D3).ToTileCoordinates();
			Point point3 = start.ToTileCoordinates();
			Point point4 = end.ToTileCoordinates();
			Point lineMinOffset = new Point(point.X - point3.X, point.Y - point3.Y);
			Point lineMaxOffset = new Point(point2.X - point3.X, point2.Y - point3.Y);
			return Utils.PlotLine(point3.X, point3.Y, point4.X, point4.Y, (int x, int y) => Utils.PlotLine(x + lineMinOffset.X, y + lineMinOffset.Y, x + lineMaxOffset.X, y + lineMaxOffset.Y, plot, false), true);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0042BC94 File Offset: 0x00429E94
		public static bool PlotTileTale(Vector2D start, Vector2D end, double width, Utils.TileActionAttempt plot)
		{
			double halfWidth = width / 2.0;
			Vector2D vector2D = end - start;
			Vector2D vector2D2 = vector2D / vector2D.Length();
			Vector2D perpOffset = new Vector2D(-vector2D2.Y, vector2D2.X);
			Point pointStart = start.ToTileCoordinates();
			Point point = end.ToTileCoordinates();
			int length = 0;
			Utils.PlotLine(pointStart.X, pointStart.Y, point.X, point.Y, delegate(int <p0>, int <p1>)
			{
				int length2 = length;
				length = length2 + 1;
				return true;
			}, true);
			int length3 = length;
			length = length3 - 1;
			int curLength = 0;
			return Utils.PlotLine(pointStart.X, pointStart.Y, point.X, point.Y, delegate(int x, int y)
			{
				int curLength;
				double num = 1.0 - (double)curLength / (double)length;
				curLength = curLength;
				curLength++;
				Point point2 = (start - perpOffset * halfWidth * num).ToTileCoordinates();
				Point point3 = (start + perpOffset * halfWidth * num).ToTileCoordinates();
				Point point4 = new Point(point2.X - pointStart.X, point2.Y - pointStart.Y);
				Point point5 = new Point(point3.X - pointStart.X, point3.Y - pointStart.Y);
				return Utils.PlotLine(x + point4.X, y + point4.Y, x + point5.X, y + point5.Y, plot, false);
			}, true);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0042BD9C File Offset: 0x00429F9C
		public static void FloodFillTile(Point point, float maxDist, Utils.TileActionAttempt plot)
		{
			if (!WorldGen.InWorld(point, 0))
			{
				return;
			}
			List<Point> floodFillQueue = Utils._floodFillQueue1;
			List<Point> floodFillQueue2 = Utils._floodFillQueue2;
			BitSet2D floodFillBitset = Utils._floodFillBitset;
			floodFillBitset.Reset(point, (int)Math.Ceiling((double)maxDist) + 1);
			floodFillQueue2.Clear();
			floodFillQueue2.Add(point);
			floodFillBitset.Add(point);
			while (floodFillQueue2.Count > 0)
			{
				Utils.Swap<List<Point>>(ref floodFillQueue, ref floodFillQueue2);
				floodFillQueue2.Clear();
				foreach (Point point2 in floodFillQueue)
				{
					if (plot(point2.X, point2.Y))
					{
						Point point3 = new Point(point2.X - 1, point2.Y);
						if (WorldGen.InWorld(point3, 0) && floodFillBitset.Add(point3))
						{
							floodFillQueue2.Add(point3);
						}
						point3 = new Point(point2.X + 1, point2.Y);
						if (WorldGen.InWorld(point3, 0) && floodFillBitset.Add(point3))
						{
							floodFillQueue2.Add(point3);
						}
						point3 = new Point(point2.X, point2.Y - 1);
						if (WorldGen.InWorld(point3, 0) && floodFillBitset.Add(point3))
						{
							floodFillQueue2.Add(point3);
						}
						point3 = new Point(point2.X, point2.Y + 1);
						if (WorldGen.InWorld(point3, 0) && floodFillBitset.Add(point3))
						{
							floodFillQueue2.Add(point3);
						}
					}
				}
			}
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0042BF40 File Offset: 0x0042A140
		public static int RandomConsecutive(double random, int odds)
		{
			return (int)Math.Log(1.0 - random, 1.0 / (double)odds);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0042A442 File Offset: 0x00428642
		public static Vector2 RandomVector2(UnifiedRandom random, float min, float max)
		{
			return new Vector2((max - min) * (float)random.NextDouble() + min, (max - min) * (float)random.NextDouble() + min);
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0042A4EE File Offset: 0x004286EE
		public static Vector2D RandomVector2D(UnifiedRandom random, double min, double max)
		{
			return new Vector2D((max - min) * random.NextDouble() + min, (max - min) * random.NextDouble() + min);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0042BF5F File Offset: 0x0042A15F
		public static bool IndexInRange<T>(this T[] t, int index)
		{
			return index >= 0 && index < t.Length;
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0042BF6D File Offset: 0x0042A16D
		public static bool IndexInRange<T>(this List<T> t, int index)
		{
			return index >= 0 && index < t.Count;
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0042A3B4 File Offset: 0x004285B4
		public static T SelectRandom<T>(UnifiedRandom random, params T[] choices)
		{
			return choices[random.Next(choices.Length)];
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0042BF80 File Offset: 0x0042A180
		public static void DrawBorderStringFourWay(SpriteBatch sb, DynamicSpriteFont font, string text, float x, float y, Color textColor, Color borderColor, Vector2 origin, float scale = 1f)
		{
			Color color = borderColor;
			Vector2 zero = Vector2.Zero;
			int i = 0;
			while (i < 5)
			{
				switch (i)
				{
				case 0:
					zero.X = x - 2f;
					zero.Y = y;
					break;
				case 1:
					zero.X = x + 2f;
					zero.Y = y;
					break;
				case 2:
					zero.X = x;
					zero.Y = y - 2f;
					break;
				case 3:
					zero.X = x;
					zero.Y = y + 2f;
					break;
				case 4:
					goto IL_90;
				default:
					goto IL_90;
				}
				IL_A4:
				DynamicSpriteFontExtensionMethods.DrawString(sb, font, text, zero, color, 0f, origin, scale, SpriteEffects.None, 0f, null, null);
				i++;
				continue;
				IL_90:
				zero.X = x;
				zero.Y = y;
				color = textColor;
				goto IL_A4;
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0042C058 File Offset: 0x0042A258
		public static Vector2 DrawBorderStringMeasured(SpriteBatch sb, string text, Vector2 pos, Color color, float scale = 1f, float anchorx = 0f, float anchory = 0f, int maxCharactersDisplayed = -1)
		{
			if (maxCharactersDisplayed != -1)
			{
				text = Utils.TrimUserString(text, maxCharactersDisplayed);
			}
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			Vector2 vector = value.MeasureString(text);
			ChatManager.DrawColorCodedStringWithShadow(sb, value, text, pos, color, 0f, new Vector2(anchorx, anchory) * vector, new Vector2(scale), -1f, 1.5f);
			return vector * scale;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0042C0C0 File Offset: 0x0042A2C0
		public static void DrawBorderString(SpriteBatch sb, string text, Vector2 pos, Color color, float scale = 1f, float anchorx = 0f, float anchory = 0f, int maxCharactersDisplayed = -1)
		{
			if (maxCharactersDisplayed != -1)
			{
				text = Utils.TrimUserString(text, maxCharactersDisplayed);
			}
			DynamicSpriteFont value = FontAssets.MouseText.Value;
			Vector2 origin = (anchorx == 0f && anchory == 0f) ? Vector2.Zero : (new Vector2(anchorx, anchory) * value.MeasureString(text));
			ChatManager.DrawColorCodedStringWithShadow(sb, value, text, pos, color, 0f, origin, new Vector2(scale), -1f, 1.5f);
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0042C138 File Offset: 0x0042A338
		public static Vector2 DrawBorderStringBig(SpriteBatch spriteBatch, string text, Vector2 pos, Color color, float scale = 1f, float anchorx = 0f, float anchory = 0f, int maxCharactersDisplayed = -1)
		{
			if (maxCharactersDisplayed != -1 && text.Length > maxCharactersDisplayed)
			{
				text.Substring(0, maxCharactersDisplayed);
			}
			DynamicSpriteFont value = FontAssets.DeathText.Value;
			for (int i = -1; i < 2; i++)
			{
				for (int j = -1; j < 2; j++)
				{
					DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, value, text, pos + new Vector2((float)i, (float)j), Color.Black, 0f, new Vector2(anchorx, anchory) * value.MeasureString(text), scale, SpriteEffects.None, 0f, null, null);
				}
			}
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, value, text, pos, color, 0f, new Vector2(anchorx, anchory) * value.MeasureString(text), scale, SpriteEffects.None, 0f, null, null);
			return value.MeasureString(text) * scale;
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0042C1FD File Offset: 0x0042A3FD
		public static void DrawInvBG(SpriteBatch sb, Rectangle R, Color c = default(Color))
		{
			Utils.DrawInvBG(sb, R.X, R.Y, R.Width, R.Height, c);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0042C21E File Offset: 0x0042A41E
		public static void DrawInvBG(SpriteBatch sb, float x, float y, float w, float h, Color c = default(Color))
		{
			Utils.DrawInvBG(sb, (int)x, (int)y, (int)w, (int)h, c);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0042C234 File Offset: 0x0042A434
		public static void DrawInvBG(SpriteBatch sb, int x, int y, int w, int h, Color c = default(Color))
		{
			if (c == default(Color))
			{
				c = new Color(63, 65, 151, 255) * 0.785f;
			}
			Texture2D value = TextureAssets.InventoryBack13.Value;
			if (w < 20)
			{
				w = 20;
			}
			if (h < 20)
			{
				h = 20;
			}
			sb.Draw(value, new Rectangle(x, y, 10, 10), new Rectangle?(new Rectangle(0, 0, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + 10, y, w - 20, 10), new Rectangle?(new Rectangle(10, 0, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + w - 10, y, 10, 10), new Rectangle?(new Rectangle(value.Width - 10, 0, 10, 10)), c);
			sb.Draw(value, new Rectangle(x, y + 10, 10, h - 20), new Rectangle?(new Rectangle(0, 10, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + 10, y + 10, w - 20, h - 20), new Rectangle?(new Rectangle(10, 10, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + w - 10, y + 10, 10, h - 20), new Rectangle?(new Rectangle(value.Width - 10, 10, 10, 10)), c);
			sb.Draw(value, new Rectangle(x, y + h - 10, 10, 10), new Rectangle?(new Rectangle(0, value.Height - 10, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + 10, y + h - 10, w - 20, 10), new Rectangle?(new Rectangle(10, value.Height - 10, 10, 10)), c);
			sb.Draw(value, new Rectangle(x + w - 10, y + h - 10, 10, 10), new Rectangle?(new Rectangle(value.Width - 10, value.Height - 10, 10, 10)), c);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x0042C44C File Offset: 0x0042A64C
		public static string ReadEmbeddedResource(string path)
		{
			string result;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
			{
				using (StreamReader streamReader = new StreamReader(manifestResourceStream))
				{
					result = streamReader.ReadToEnd();
				}
			}
			return result;
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0042C4A8 File Offset: 0x0042A6A8
		public static void DrawSplicedPanel(SpriteBatch sb, Texture2D texture, int x, int y, int w, int h, int leftEnd, int rightEnd, int topEnd, int bottomEnd, Color c)
		{
			if (w < leftEnd + rightEnd)
			{
				w = leftEnd + rightEnd;
			}
			if (h < topEnd + bottomEnd)
			{
				h = topEnd + bottomEnd;
			}
			sb.Draw(texture, new Rectangle(x, y, leftEnd, topEnd), new Rectangle?(new Rectangle(0, 0, leftEnd, topEnd)), c);
			sb.Draw(texture, new Rectangle(x + leftEnd, y, w - leftEnd - rightEnd, topEnd), new Rectangle?(new Rectangle(leftEnd, 0, texture.Width - leftEnd - rightEnd, topEnd)), c);
			sb.Draw(texture, new Rectangle(x + w - rightEnd, y, topEnd, rightEnd), new Rectangle?(new Rectangle(texture.Width - rightEnd, 0, rightEnd, topEnd)), c);
			sb.Draw(texture, new Rectangle(x, y + topEnd, leftEnd, h - topEnd - bottomEnd), new Rectangle?(new Rectangle(0, topEnd, leftEnd, texture.Height - topEnd - bottomEnd)), c);
			sb.Draw(texture, new Rectangle(x + leftEnd, y + topEnd, w - leftEnd - rightEnd, h - topEnd - bottomEnd), new Rectangle?(new Rectangle(leftEnd, topEnd, texture.Width - leftEnd - rightEnd, texture.Height - topEnd - bottomEnd)), c);
			sb.Draw(texture, new Rectangle(x + w - rightEnd, y + topEnd, rightEnd, h - topEnd - bottomEnd), new Rectangle?(new Rectangle(texture.Width - rightEnd, topEnd, rightEnd, texture.Height - topEnd - bottomEnd)), c);
			sb.Draw(texture, new Rectangle(x, y + h - bottomEnd, leftEnd, bottomEnd), new Rectangle?(new Rectangle(0, texture.Height - bottomEnd, leftEnd, bottomEnd)), c);
			sb.Draw(texture, new Rectangle(x + leftEnd, y + h - bottomEnd, w - leftEnd - rightEnd, bottomEnd), new Rectangle?(new Rectangle(leftEnd, texture.Height - bottomEnd, texture.Width - leftEnd - rightEnd, bottomEnd)), c);
			sb.Draw(texture, new Rectangle(x + w - rightEnd, y + h - bottomEnd, rightEnd, bottomEnd), new Rectangle?(new Rectangle(texture.Width - rightEnd, texture.Height - bottomEnd, rightEnd, bottomEnd)), c);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0042C6E5 File Offset: 0x0042A8E5
		public static void DrawSettingsPanel(SpriteBatch spriteBatch, Vector2 position, float width, Color color)
		{
			Utils.DrawPanel(TextureAssets.SettingsPanel.Value, 2, 0, spriteBatch, position, width, color);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0042C6E5 File Offset: 0x0042A8E5
		public static void DrawSettings2Panel(SpriteBatch spriteBatch, Vector2 position, float width, Color color)
		{
			Utils.DrawPanel(TextureAssets.SettingsPanel.Value, 2, 0, spriteBatch, position, width, color);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0042C6FC File Offset: 0x0042A8FC
		public static void DrawPanel(Texture2D texture, int edgeWidth, int edgeShove, SpriteBatch spriteBatch, Vector2 position, float width, Color color)
		{
			spriteBatch.Draw(texture, position, new Rectangle?(new Rectangle(0, 0, edgeWidth, texture.Height)), color);
			spriteBatch.Draw(texture, new Vector2(position.X + (float)edgeWidth, position.Y), new Rectangle?(new Rectangle(edgeWidth + edgeShove, 0, texture.Width - (edgeWidth + edgeShove) * 2, texture.Height)), color, 0f, Vector2.Zero, new Vector2((width - (float)(edgeWidth * 2)) / (float)(texture.Width - (edgeWidth + edgeShove) * 2), 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(texture, new Vector2(position.X + width - (float)edgeWidth, position.Y), new Rectangle?(new Rectangle(texture.Width - edgeWidth, 0, edgeWidth, texture.Height)), color);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0042C7D4 File Offset: 0x0042A9D4
		public static void DrawRectangle(SpriteBatch sb, Vector2 start, Vector2 end, Color colorStart, Color colorEnd, float width)
		{
			Utils.DrawLine(sb, start, new Vector2(start.X, end.Y), colorStart, colorEnd, width);
			Utils.DrawLine(sb, start, new Vector2(end.X, start.Y), colorStart, colorEnd, width);
			Utils.DrawLine(sb, end, new Vector2(start.X, end.Y), colorStart, colorEnd, width);
			Utils.DrawLine(sb, end, new Vector2(end.X, start.Y), colorStart, colorEnd, width);
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0042C858 File Offset: 0x0042AA58
		public static void DrawLaser(SpriteBatch sb, Texture2D tex, Vector2 start, Vector2 end, Vector2 scale, Utils.LaserLineFraming framing)
		{
			Vector2 vector = Vector2.Normalize(end - start);
			float num = (end - start).Length();
			float rotation = vector.ToRotation() - 1.5707964f;
			if (vector.HasNaNs())
			{
				return;
			}
			float num2;
			Rectangle rectangle;
			Vector2 vector2;
			Color color;
			framing(0, start, num, default(Rectangle), out num2, out rectangle, out vector2, out color);
			sb.Draw(tex, start, new Rectangle?(rectangle), color, rotation, rectangle.Size() / 2f, scale, SpriteEffects.None, 0f);
			num -= num2 * scale.Y;
			Vector2 vector3 = start + vector * ((float)rectangle.Height - vector2.Y) * scale.Y;
			if (num > 0f)
			{
				float num3 = 0f;
				while (num3 + 1f < num)
				{
					framing(1, vector3, num - num3, rectangle, out num2, out rectangle, out vector2, out color);
					if (num2 < 1f)
					{
						num2 = 1f;
					}
					if (scale.Y < 0.05f)
					{
						scale.Y = 0.05f;
					}
					if (num - num3 < (float)rectangle.Height)
					{
						num2 *= (num - num3) / (float)rectangle.Height;
						rectangle.Height = (int)(num - num3);
					}
					sb.Draw(tex, vector3, new Rectangle?(rectangle), color, rotation, vector2, scale, SpriteEffects.None, 0f);
					num3 += num2 * scale.Y;
					vector3 += vector * num2 * scale.Y;
				}
			}
			framing(2, vector3, num, default(Rectangle), out num2, out rectangle, out vector2, out color);
			sb.Draw(tex, vector3, new Rectangle?(rectangle), color, rotation, vector2, scale, SpriteEffects.None, 0f);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0042CA28 File Offset: 0x0042AC28
		public static void DrawLine(SpriteBatch spriteBatch, Point start, Point end, Color color)
		{
			Utils.DrawLine(spriteBatch, new Vector2((float)(start.X << 4), (float)(start.Y << 4)), new Vector2((float)(end.X << 4), (float)(end.Y << 4)), color);
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0042CA60 File Offset: 0x0042AC60
		public static void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color)
		{
			float num = Vector2.Distance(start, end);
			Vector2 vector = (end - start) / num;
			Vector2 value = start;
			Vector2 screenPosition = Main.screenPosition;
			float rotation = vector.ToRotation();
			for (float num2 = 0f; num2 <= num; num2 += 4f)
			{
				float num3 = num2 / num;
				spriteBatch.Draw(TextureAssets.BlackTile.Value, value - screenPosition, null, new Color(new Vector4(num3, num3, num3, 1f) * color.ToVector4()), rotation, Vector2.Zero, 0.25f, SpriteEffects.None, 0f);
				value = start + num2 * vector;
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0042CB14 File Offset: 0x0042AD14
		public static void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color colorStart, Color colorEnd, float width)
		{
			float num = Vector2.Distance(start, end);
			float rotation = (end - start).ToRotation();
			int num2 = Math.Min(5, (int)num);
			if (colorStart == colorEnd)
			{
				num2 = 1;
			}
			for (int i = 0; i < num2; i++)
			{
				spriteBatch.Draw(TextureAssets.BlackTile.Value, Vector2.Lerp(start, end, (float)i / (float)num2) - Main.screenPosition, null, Color.Lerp(colorStart, colorEnd, ((float)i + 0.5f) / (float)num2), rotation, new Vector2(0f, 8f), new Vector2(num / (float)num2 / 16f, width / 16f), SpriteEffects.None, 0f);
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0042CBC7 File Offset: 0x0042ADC7
		public static void DrawRectForTilesInWorld(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			Utils.DrawRectForTilesInWorld(spriteBatch, new Point(rect.X, rect.Y), new Point(rect.X + rect.Width, rect.Y + rect.Height), color);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0042CC00 File Offset: 0x0042AE00
		public static void DrawRectForTilesInWorld(SpriteBatch spriteBatch, Point start, Point end, Color color)
		{
			Utils.DrawRect(spriteBatch, new Vector2((float)(start.X << 4), (float)(start.Y << 4)), new Vector2((float)((end.X << 4) - 4), (float)((end.Y << 4) - 4)), color);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0042CC3B File Offset: 0x0042AE3B
		public static void DrawRect(SpriteBatch spriteBatch, Rectangle rect, Color color)
		{
			Utils.DrawRect(spriteBatch, new Vector2((float)rect.X, (float)rect.Y), new Vector2((float)(rect.X + rect.Width), (float)(rect.Y + rect.Height)), color);
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0042CC78 File Offset: 0x0042AE78
		public static void DrawRect(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color)
		{
			Utils.DrawLine(spriteBatch, start, new Vector2(start.X, end.Y), color);
			Utils.DrawLine(spriteBatch, start, new Vector2(end.X, start.Y), color);
			Utils.DrawLine(spriteBatch, end, new Vector2(start.X, end.Y), color);
			Utils.DrawLine(spriteBatch, end, new Vector2(end.X, start.Y), color);
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0042CCE9 File Offset: 0x0042AEE9
		public static void DrawRect(SpriteBatch spriteBatch, Vector2 topLeft, Vector2 topRight, Vector2 bottomRight, Vector2 bottomLeft, Color color)
		{
			Utils.DrawLine(spriteBatch, topLeft, topRight, color);
			Utils.DrawLine(spriteBatch, topRight, bottomRight, color);
			Utils.DrawLine(spriteBatch, bottomRight, bottomLeft, color);
			Utils.DrawLine(spriteBatch, bottomLeft, topLeft, color);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0042CD18 File Offset: 0x0042AF18
		public static void DrawSelectedCraftingBarIndicator(SpriteBatch spriteBatch, int craftX, int craftY)
		{
			int num = 16;
			Color ourFavoriteColor = Main.OurFavoriteColor;
			float num2 = 16f;
			for (float num3 = num2; num3 > 0f; num3 -= 1f)
			{
				float num4 = 1f - num3 / num2;
				spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(craftX - 16, craftY + num + (int)num3 * -1, 32, 2), ourFavoriteColor * (num4 * 0.6f));
			}
			spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(craftX - 16, craftY + num, 32, 4), ourFavoriteColor);
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0042CDA8 File Offset: 0x0042AFA8
		public static void DrawCursorSingle(SpriteBatch sb, Color color, float rot = float.NaN, float scale = 1f, Vector2 manualPosition = default(Vector2), int cursorSlot = 0, int specialMode = 0)
		{
			bool flag = false;
			bool flag2 = true;
			bool flag3 = true;
			Vector2 zero = Vector2.Zero;
			Vector2 value = new Vector2((float)Main.mouseX, (float)Main.mouseY);
			if (manualPosition != Vector2.Zero)
			{
				value = manualPosition;
			}
			if (float.IsNaN(rot))
			{
				rot = 0f;
			}
			else
			{
				flag = true;
				rot -= 2.3561945f;
			}
			if (cursorSlot == 4 || cursorSlot == 5)
			{
				flag2 = false;
				zero = new Vector2(8f);
				if (flag && specialMode == 0)
				{
					float num = rot;
					if (num < 0f)
					{
						num += 6.2831855f;
					}
					for (float num2 = 0f; num2 < 4f; num2 += 1f)
					{
						if (Math.Abs(num - 1.5707964f * num2) <= 0.7853982f)
						{
							rot = 1.5707964f * num2;
							break;
						}
					}
				}
			}
			Vector2 value2 = Vector2.One;
			if ((Main.ThickMouse && cursorSlot == 0) || cursorSlot == 1)
			{
				value2 = Main.DrawThickCursor(cursorSlot == 1);
			}
			if (flag2)
			{
				sb.Draw(TextureAssets.Cursors[cursorSlot].Value, value + value2 + Vector2.One, null, color.MultiplyRGB(new Color(0.2f, 0.2f, 0.2f, 0.5f)), rot, zero, scale * 1.1f, SpriteEffects.None, 0f);
			}
			if (flag3)
			{
				sb.Draw(TextureAssets.Cursors[cursorSlot].Value, value + value2, null, color, rot, zero, scale, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0042CF30 File Offset: 0x0042B130
		public static bool TryOperateInLock(object _lock, Action action)
		{
			if (!Monitor.TryEnter(_lock))
			{
				return false;
			}
			bool result;
			try
			{
				action();
				result = true;
			}
			finally
			{
				Monitor.Exit(_lock);
			}
			return result;
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0042CF6C File Offset: 0x0042B16C
		public static bool ParseCommandPrefix(string text, string prefix, out string remainder)
		{
			remainder = "";
			if (!text.StartsWith(prefix, true, CultureInfo.InvariantCulture))
			{
				return false;
			}
			if (text.Length == prefix.Length)
			{
				return true;
			}
			if (text[prefix.Length] != ' ')
			{
				return false;
			}
			remainder = text.Substring(prefix.Length + 1);
			return true;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0042CFC4 File Offset: 0x0042B1C4
		public static string TrimUserString(string s, int length)
		{
			if (s.Length <= length)
			{
				return s;
			}
			if (length > 0 && char.IsHighSurrogate(s[length - 1]))
			{
				length--;
			}
			return s.Substring(0, length);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0042CFF2 File Offset: 0x0042B1F2
		public static string TrimLastCharacter(string s)
		{
			return Utils.TrimUserString(s, s.Length - 1);
		}

		// Token: 0x0400124B RID: 4683
		public static readonly int MaxFloatInt = 16777216;

		// Token: 0x0400124C RID: 4684
		public const long MaxCoins = 9999999999L;

		// Token: 0x0400124D RID: 4685
		public static Dictionary<DynamicSpriteFont, float[]> charLengths = new Dictionary<DynamicSpriteFont, float[]>();

		// Token: 0x0400124E RID: 4686
		private static Regex _substitutionRegex = new Regex("{(\\?(?:!)?)?([a-zA-Z][\\w\\.]*)}", RegexOptions.Compiled);

		// Token: 0x0400124F RID: 4687
		private const ulong RANDOM_MULTIPLIER = 25214903917UL;

		// Token: 0x04001250 RID: 4688
		private const ulong RANDOM_ADD = 11UL;

		// Token: 0x04001251 RID: 4689
		private const ulong RANDOM_MASK = 281474976710655UL;

		// Token: 0x04001252 RID: 4690
		private static readonly List<Point> _floodFillQueue1 = new List<Point>(2500);

		// Token: 0x04001253 RID: 4691
		private static readonly List<Point> _floodFillQueue2 = new List<Point>(2500);

		// Token: 0x04001254 RID: 4692
		private static readonly BitSet2D _floodFillBitset = new BitSet2D();

		// Token: 0x020000CE RID: 206
		// (Invoke) Token: 0x06001347 RID: 4935
		public delegate bool TileActionAttempt(int x, int y);

		// Token: 0x020000CF RID: 207
		// (Invoke) Token: 0x0600134B RID: 4939
		public delegate void LaserLineFraming(int stage, Vector2 currentPosition, float distanceLeft, Rectangle lastFrame, out float distanceCovered, out Rectangle frame, out Vector2 origin, out Color color);

		// Token: 0x020000D0 RID: 208
		// (Invoke) Token: 0x0600134F RID: 4943
		public delegate Color ColorLerpMethod(float percent);

		// Token: 0x020000D1 RID: 209
		public class RandomTeleportationAttemptSettings
		{
			// Token: 0x04001255 RID: 4693
			public Vector2 teleporteeSize;

			// Token: 0x04001256 RID: 4694
			public Vector2 teleporteeVelocity;

			// Token: 0x04001257 RID: 4695
			public float teleporteeGravityDirection;

			// Token: 0x04001258 RID: 4696
			public bool mostlySolidFloor;

			// Token: 0x04001259 RID: 4697
			public bool avoidLava;

			// Token: 0x0400125A RID: 4698
			public bool avoidAnyLiquid;

			// Token: 0x0400125B RID: 4699
			public bool avoidHurtTiles;

			// Token: 0x0400125C RID: 4700
			public bool avoidWalls;

			// Token: 0x0400125D RID: 4701
			public int attemptsBeforeGivingUp;

			// Token: 0x0400125E RID: 4702
			public int maximumFallDistanceFromOrignalPoint;

			// Token: 0x0400125F RID: 4703
			public bool strictRange;

			// Token: 0x04001260 RID: 4704
			public int[] tilesToAvoid;

			// Token: 0x04001261 RID: 4705
			public int tilesToAvoidRange;

			// Token: 0x04001262 RID: 4706
			public bool allowSolidTopFloor;

			// Token: 0x04001263 RID: 4707
			public Func<int, int, Tile, Tile, Tile, bool> specializedConditions;
		}

		// Token: 0x020000D2 RID: 210
		public struct ChaseResults
		{
			// Token: 0x04001264 RID: 4708
			public bool InterceptionHappens;

			// Token: 0x04001265 RID: 4709
			public Vector2 InterceptionPosition;

			// Token: 0x04001266 RID: 4710
			public float InterceptionTime;

			// Token: 0x04001267 RID: 4711
			public Vector2 ChaserVelocity;
		}
	}
}
