using System;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x02000031 RID: 49
	public class Star
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00012424 File Offset: 0x00010624
		public static void NightSetup()
		{
			Star.starfallBoost = 1f;
			int maxValue = 10;
			int maxValue2 = 3;
			if (Main.tenthAnniversaryWorld)
			{
				maxValue = 5;
				maxValue2 = 2;
			}
			if (Main.rand.Next(maxValue) == 0)
			{
				Star.starfallBoost = (float)Main.rand.Next(300, 501) * 0.01f;
			}
			else if (Main.rand.Next(maxValue2) == 0)
			{
				Star.starfallBoost = (float)Main.rand.Next(100, 151) * 0.01f;
			}
			Star.starFallCount = 0;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000124AC File Offset: 0x000106AC
		public static void StarFall(float positionX)
		{
			Star.starFallCount++;
			int num = -1;
			float num2 = -1f;
			float num3 = positionX / Main.rightWorld * (float)Main.MaxWorldViewSize.X;
			for (int i = 0; i < Main.numStars; i++)
			{
				if (!Main.star[i].hidden && !Main.star[i].falling)
				{
					float num4 = Math.Abs(Main.star[i].position.X - num3);
					if (num2 == -1f || num4 < num2)
					{
						num = i;
						num2 = num4;
					}
				}
			}
			if (num >= 0)
			{
				Main.star[num].Fall();
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001254C File Offset: 0x0001074C
		public static void SpawnStars(int s = -1)
		{
			FastRandom fastRandom = FastRandom.CreateWithRandomSeed();
			int num = fastRandom.Next(200, 400);
			int num2 = 0;
			int num3 = num;
			if (s >= 0)
			{
				num2 = s;
				num3 = s + 1;
			}
			for (int i = num2; i < num3; i++)
			{
				Main.star[i] = new Star();
				if (s >= 0)
				{
					Main.star[i].fadeIn = 1f;
					int num4 = 10;
					int num5 = -2000;
					for (int j = 0; j < num4; j++)
					{
						float num6 = (float)fastRandom.Next(1921);
						int num7 = 2000;
						for (int k = 0; k < Main.numStars; k++)
						{
							if (k != s && !Main.star[k].hidden && !Main.star[k].falling)
							{
								int num8 = (int)Math.Abs(num6 - Main.star[k].position.X);
								if (num8 < num7)
								{
									num7 = num8;
								}
							}
						}
						if (s == 0 || num7 > num5)
						{
							num5 = num7;
							Main.star[i].position.X = num6;
						}
					}
				}
				else
				{
					Main.star[i].position.X = (float)fastRandom.Next(1921);
				}
				Main.star[i].position.Y = (float)fastRandom.Next(1201);
				Main.star[i].rotation = (float)fastRandom.Next(628) * 0.01f;
				Main.star[i].scale = (float)fastRandom.Next(70, 130) * 0.006f;
				Main.star[i].type = fastRandom.Next(0, 4);
				Main.star[i].twinkle = (float)fastRandom.Next(60, 101) * 0.01f;
				Main.star[i].twinkleSpeed = (float)fastRandom.Next(30, 110) * 0.0001f;
				Main.star[i].velocity *= 0f;
				if (fastRandom.Next(2) == 0)
				{
					Main.star[i].twinkleSpeed *= -1f;
				}
				Main.star[i].rotationSpeed = (float)fastRandom.Next(5, 50) * 0.0001f;
				if (fastRandom.Next(2) == 0)
				{
					Main.star[i].rotationSpeed *= -1f;
				}
				if (fastRandom.Next(40) == 0)
				{
					Main.star[i].scale *= 2f;
					Main.star[i].twinkleSpeed /= 2f;
					Main.star[i].rotationSpeed /= 2f;
				}
			}
			if (s == -1)
			{
				Main.numStars = num;
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001282C File Offset: 0x00010A2C
		public void Fall()
		{
			if (WorldGen.SecretSeed.anySecretSeedIsActive && !Main.starGame)
			{
				return;
			}
			this.fallTime = 0;
			this.falling = true;
			this.fallSpeed.Y = (float)Main.rand.Next(700, 1001) * 0.01f;
			this.fallSpeed.X = (float)Main.rand.Next(-400, 401) * 0.01f;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000128A4 File Offset: 0x00010AA4
		public void Update()
		{
			if (this.falling && !this.hidden)
			{
				this.fallTime += Main.dayRate;
				this.position += this.fallSpeed * (float)(Main.dayRate + 99) / 100f;
				if (this.position.Y > 1500f)
				{
					this.hidden = true;
				}
				if (Main.starGame && this.position.Length() > 99999f)
				{
					this.hidden = true;
				}
				this.twinkle += this.twinkleSpeed * 3f;
				if (this.twinkle > 1f)
				{
					this.twinkle = 1f;
					this.twinkleSpeed *= -1f;
				}
				else if ((double)this.twinkle < 0.6)
				{
					this.twinkle = 0.6f;
					this.twinkleSpeed *= -1f;
				}
				this.rotation += 0.5f;
				if ((double)this.rotation > 6.28)
				{
					this.rotation -= 6.28f;
				}
				if (this.rotation < 0f)
				{
					this.rotation += 6.28f;
					return;
				}
			}
			else
			{
				if (this.fadeIn > 0f)
				{
					float num = 6.1728395E-05f * (float)Main.dayRate;
					num *= 10f;
					this.fadeIn -= num;
					if (this.fadeIn < 0f)
					{
						this.fadeIn = 0f;
					}
				}
				this.twinkle += this.twinkleSpeed;
				if (this.twinkle > 1f)
				{
					this.twinkle = 1f;
					this.twinkleSpeed *= -1f;
				}
				else if ((double)this.twinkle < 0.6)
				{
					this.twinkle = 0.6f;
					this.twinkleSpeed *= -1f;
				}
				this.rotation += this.rotationSpeed;
				if ((double)this.rotation > 6.28)
				{
					this.rotation -= 6.28f;
				}
				if (this.rotation < 0f)
				{
					this.rotation += 6.28f;
				}
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00012B1C File Offset: 0x00010D1C
		public static void UpdateStars()
		{
			if (Main.onlyDrawFancyUI)
			{
				return;
			}
			if (!Main.dayTime)
			{
				Star.dayCheck = false;
			}
			else if (!Star.dayCheck && Main.time >= 27000.0)
			{
				for (int i = 0; i < Main.numStars; i++)
				{
					if (Main.star[i].hidden)
					{
						Star.SpawnStars(i);
					}
				}
			}
			for (int j = 0; j < Main.numStars; j++)
			{
				Main.star[j].Update();
			}
			if (Main.gameMenu && WorldGen.generatingWorld && WorldGen.SecretSeed.anySecretSeedIsActive)
			{
				for (int k = 0; k < Main.numStars; k++)
				{
					if (!Main.star[k].falling && !Main.star[k].hidden && Main.star[k].scale > 0f)
					{
						for (int l = 0; l < Main.numStars; l++)
						{
							if (k != l && !Main.star[l].falling && !Main.star[l].hidden && Main.star[l].position != Main.star[k].position)
							{
								Vector2 vector = Main.star[l].position - Main.star[k].position;
								float num = vector.X * vector.X + vector.Y * vector.Y;
								vector *= 0.005f * Main.star[l].scale;
								if (num != 0f)
								{
									if (vector.X != 0f)
									{
										Star star = Main.star[k];
										star.velocity.X = star.velocity.X + vector.X / num / Main.star[k].scale;
									}
									if (vector.Y != 0f)
									{
										Star star2 = Main.star[k];
										star2.velocity.Y = star2.velocity.Y + vector.Y / num / Main.star[k].scale;
									}
								}
								if (float.IsNaN(Main.star[k].velocity.X) || float.IsInfinity(Main.star[k].velocity.X) || float.IsNaN(Main.star[k].velocity.Y) || float.IsInfinity(Main.star[k].velocity.Y))
								{
									Main.star[k].velocity = default(Vector2);
									Main.star[k].position = default(Vector2);
									Main.star[k].hidden = true;
								}
							}
						}
						Main.star[k].position += Main.star[k].velocity;
						Main.star[k].rotation += Main.star[k].velocity.X * 0.02f;
						if (Main.star[k].position.X < 0f)
						{
							Main.star[k].velocity.X = Math.Abs(Main.star[k].velocity.X);
						}
						if (Main.star[k].position.X > (float)Main.MaxWorldViewSize.X)
						{
							Main.star[k].velocity.X = -Math.Abs(Main.star[k].velocity.X);
						}
						if (Main.star[k].position.Y < 0f)
						{
							Main.star[k].velocity.Y = Math.Abs(Main.star[k].velocity.Y);
						}
						if (Main.star[k].position.Y > (float)Main.MaxWorldViewSize.Y)
						{
							Main.star[k].velocity.Y = -Math.Abs(Main.star[k].velocity.Y);
						}
					}
				}
			}
		}

		// Token: 0x04000176 RID: 374
		public Vector2 position;

		// Token: 0x04000177 RID: 375
		public float scale;

		// Token: 0x04000178 RID: 376
		public float rotation;

		// Token: 0x04000179 RID: 377
		public int type;

		// Token: 0x0400017A RID: 378
		public float twinkle;

		// Token: 0x0400017B RID: 379
		public float twinkleSpeed;

		// Token: 0x0400017C RID: 380
		public float rotationSpeed;

		// Token: 0x0400017D RID: 381
		public bool falling;

		// Token: 0x0400017E RID: 382
		public bool hidden;

		// Token: 0x0400017F RID: 383
		public Vector2 fallSpeed;

		// Token: 0x04000180 RID: 384
		public int fallTime;

		// Token: 0x04000181 RID: 385
		public Vector2 velocity;

		// Token: 0x04000182 RID: 386
		public static bool dayCheck = false;

		// Token: 0x04000183 RID: 387
		public static float starfallBoost = 1f;

		// Token: 0x04000184 RID: 388
		public static int starFallCount = 0;

		// Token: 0x04000185 RID: 389
		public float fadeIn;
	}
}
