using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Utilities;
using Terraria.Utilities.Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x02000512 RID: 1298
	public class LightningGenerator
	{
		// Token: 0x06002FB3 RID: 12211 RVA: 0x005B6348 File Offset: 0x005B4548
		public LightningGenerator.Bolt Generate(List<LightningGenerator.Bolt> bolts, uint seed, Vector2 targetPosition, Vector2 direction, bool calcPositions, bool calcRotations)
		{
			direction = direction.RotatedBy((new LCG32Random(seed).NextDouble() * 2.0 - 1.0) * (double)this.SourceRotationLimit, default(Vector2)) * this.Length;
			LightningGenerator.Bolt result = this.GenerateBolt(bolts, seed, 0, calcPositions, targetPosition - direction, targetPosition, this.RotationStrength, (float)this.StepSize, new FloatRange(0f, 1f));
			if (calcRotations)
			{
				foreach (LightningGenerator.Bolt bolt in bolts)
				{
					bolt.rotations = LightningGenerator.CalcRotations(bolt.positions);
				}
			}
			return result;
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x005B641C File Offset: 0x005B461C
		private LightningGenerator.Bolt GenerateBolt(List<LightningGenerator.Bolt> bolts, uint seed, int depth, bool calcPositions, Vector2 startPos, Vector2 targetPos, float rotationStrength, float stepSize, FloatRange progressRange)
		{
			LCG32Random lcg32Random = new LCG32Random(seed);
			float num = 0f;
			float[] array = new float[this.Layers];
			Point b = targetPos.ToTileCoordinates();
			Vector2 vector = startPos;
			Vector2 vector2 = targetPos - startPos;
			float num2 = vector2.Length();
			vector2 /= num2;
			Vector2 value = new Vector2(vector2.Y, -vector2.X);
			int num3 = (int)Math.Max(num2 * 2f / stepSize, 1f);
			int num4 = 0;
			Vector2[] array2 = calcPositions ? new Vector2[num3] : null;
			LightningGenerator.Bolt bolt = new LightningGenerator.Bolt
			{
				positions = array2,
				forkDepth = depth,
				progressRange = progressRange
			};
			int i;
			for (i = 0; i < num3; i++)
			{
				if (calcPositions)
				{
					array2[i] = vector;
				}
				Vector2 vector3 = targetPos - vector;
				float num5 = Vector2.Dot(vector3, vector2);
				if (num5 < stepSize)
				{
					break;
				}
				float num6 = MathHelper.Clamp(1f - num5 / num2, 0f, 1f);
				if (this.SolidTileCollision && vector.ToTileCoordinates() != b && this.TileCollision(vector))
				{
					bolt.progressRange = new FloatRange(progressRange.Minimum, progressRange.Lerp(num6));
					bolt.collidedWithTile = true;
					break;
				}
				vector3 /= vector3.Length();
				float num7 = -Vector2.Dot(vector3, value);
				float num8 = Math.Max(0.01f, Math.Min(num6, 1f - num6) * this.PerpendicularDeviationFactor * 2f);
				float num9 = MathHelper.Clamp(num7 / num8, -1f, 1f);
				int num10;
				if (this.PickLayerToReroll(lcg32Random.NextDouble(), 0.5f, out num10))
				{
					float num11 = rotationStrength;
					for (int j = this.Layers - 1; j > num10; j--)
					{
						num11 /= this.LayerStrengthFactor;
					}
					float num12 = (float)lcg32Random.NextDouble() * 2f - 1f;
					num12 += (num9 - num12 * Math.Abs(num9)) / 2f;
					float num13 = num12 * num11;
					float num14 = array[num10];
					float num15 = num13 - num14;
					num += num15;
					array[num10] = num13;
					if (num10 == this.Layers - 1)
					{
						float num16 = lcg32Random.NextFloat();
						float num17 = Utils.Remap((float)num4, 0f, (float)this.MaxForksPerBolt, 1f, 0f, true);
						float num18 = num - num15 * (1f + this.ForkReflectAngleMultiplier);
						if (bolts != null && Math.Abs(num15) >= rotationStrength * this.ForkGenerationThresholdAngleFraction && this.ForkProgressRange.Contains(num6) && depth < this.MaxForkDepth && num16 < num17 && Math.Abs(num18) < 1.3962635f)
						{
							num4++;
							float num19 = (1f - num6) * this.ForkLengthMultiplier;
							Vector2 targetPos2 = vector + vector3.RotatedBy((double)num18, default(Vector2)) * num2 * num19;
							this.GenerateBolt(bolts, lcg32Random.state + 1U, depth + 1, calcPositions, vector, targetPos2, rotationStrength * this.ForkRotationStrengthMultiplier, stepSize * this.ForkStepSizeMultiplier, new FloatRange(progressRange.Lerp(num6), progressRange.Lerp(num6 + num19)));
						}
					}
				}
				float num20 = Utils.Remap(num6, this.ReduceRandomnessAfter, 1f, 0f, 1f, true);
				num20 += Utils.Remap(Math.Abs(num9), 0.5f, 1f, 0f, 1f, true);
				if (this.PickHighLayerToReroll(lcg32Random.NextDouble(), num20, out num10))
				{
					num -= array[num10];
					array[num10] = 0f;
				}
				vector += vector3.RotatedBy((double)num, default(Vector2)) * stepSize;
			}
			if (calcPositions && i < num3)
			{
				Array.Resize<Vector2>(ref array2, i + 1);
				bolt.positions = array2;
			}
			if (bolts != null && (bolt.IsMainBolt || i > 2))
			{
				bolts.Add(bolt);
			}
			return bolt;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x005B6848 File Offset: 0x005B4A48
		private bool TileCollision(Vector2 pos)
		{
			Point point = pos.ToTileCoordinates();
			if (!WorldGen.InWorld(point, 0) || Main.tile[point.X, point.Y] == null)
			{
				return false;
			}
			if (WorldGen.SolidOrSlopedTile(point.X, point.Y, false))
			{
				return true;
			}
			int liquid = (int)Main.tile[point.X, point.Y].liquid;
			return liquid > 0 && (int)pos.Y % 16 > 16 * (255 - liquid) / 255;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x005B68D4 File Offset: 0x005B4AD4
		private bool PickLayerToReroll(double r, float chance, out int layer)
		{
			for (layer = 0; layer < this.Layers; layer++)
			{
				if (r >= (double)(1f - chance))
				{
					return true;
				}
				r /= (double)chance;
			}
			return false;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x005B68FF File Offset: 0x005B4AFF
		private bool PickHighLayerToReroll(double r, float chance, out int layer)
		{
			if (!this.PickLayerToReroll(r, chance, out layer))
			{
				return false;
			}
			layer = this.Layers - 1 - layer;
			return true;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x005B691C File Offset: 0x005B4B1C
		private static float[] CalcRotations(Vector2[] positions)
		{
			float[] array = new float[positions.Length];
			LightningGenerator.CalcRotations(positions, array);
			return array;
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x005B693C File Offset: 0x005B4B3C
		public static void CalcRotations(Vector2[] positions, float[] rotations)
		{
			if (rotations.Length < 2)
			{
				return;
			}
			int i = 0;
			float num = (positions[0] - positions[1]).ToRotation();
			rotations[i++] = num;
			while (i < rotations.Length - 1)
			{
				float num2 = (positions[i] - positions[i + 1]).ToRotation();
				rotations[i++] = num + MathHelper.WrapAngle(num2 - num) / 2f;
				num = num2;
			}
			rotations[i] = num;
			LightningGenerator.SmoothRotations(rotations);
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x005B69BC File Offset: 0x005B4BBC
		private static void SmoothRotations(float[] rotations)
		{
			float num = rotations[0];
			for (int i = 1; i < rotations.Length - 1; i++)
			{
				float num2 = rotations[i];
				float num3 = rotations[i + 1];
				rotations[i] = num2 + (MathHelper.WrapAngle(num - num2) + MathHelper.WrapAngle(num3 - num2)) / 2f;
				num = num2;
			}
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x005B6A05 File Offset: 0x005B4C05
		public bool CanHitTarget(uint seed, Vector2 targetPosition, Vector2? direction = null)
		{
			return !this.Generate(null, seed, targetPosition, direction, false, false).collidedWithTile;
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x005B6A1B File Offset: 0x005B4C1B
		public LightningGenerator.Bolt GenerateMainBoltPath(uint seed, Vector2 targetPosition, Vector2? direction = null)
		{
			return this.Generate(null, seed, targetPosition, direction, true, false);
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x005B6A2C File Offset: 0x005B4C2C
		public LightningGenerator.Bolt Generate(List<LightningGenerator.Bolt> bolts, uint seed, Vector2 targetPosition, Vector2? direction = null, bool calcPositions = true, bool calcRotations = true)
		{
			return this.Generate(bolts, seed, targetPosition, direction ?? Vector2.UnitY, calcPositions, calcRotations);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x005B6A60 File Offset: 0x005B4C60
		public static LightningGenerator GetArcSurgeWeaponGenerator(Vector2 start, Vector2 end)
		{
			float fromValue = Vector2.Distance(start, end);
			return new LightningGenerator
			{
				SourceRotationLimit = 0f,
				Length = 1f,
				RotationStrength = 0.7f,
				StepSize = 6,
				Layers = 5,
				LayerStrengthFactor = 1.2f,
				PerpendicularDeviationFactor = Utils.Remap(fromValue, 0f, 1000f, 5f, 1f, true),
				ReduceRandomnessAfter = 0.7f,
				ForkGenerationThresholdAngleFraction = Utils.Remap(fromValue, 0f, 1000f, 0.3f, 0.5f, true),
				ForkReflectAngleMultiplier = Utils.Remap(fromValue, 0f, 1000f, 0.6f, 0.2f, true),
				ForkRotationStrengthMultiplier = 0.9f,
				ForkStepSizeMultiplier = 0.8f,
				ForkLengthMultiplier = 0.7f,
				MaxForksPerBolt = 3,
				MaxForkDepth = 3,
				ForkProgressRange = new FloatRange(Utils.Remap(fromValue, 0f, 1000f, 0.1f, 0.5f, true), 0.8f),
				SolidTileCollision = true
			};
		}

		// Token: 0x04005FE4 RID: 24548
		public bool SolidTileCollision;

		// Token: 0x04005FE5 RID: 24549
		public float SourceRotationLimit = 0.34906587f;

		// Token: 0x04005FE6 RID: 24550
		public float Length = 1000f;

		// Token: 0x04005FE7 RID: 24551
		public float RotationStrength;

		// Token: 0x04005FE8 RID: 24552
		public int StepSize;

		// Token: 0x04005FE9 RID: 24553
		public int Layers;

		// Token: 0x04005FEA RID: 24554
		public float LayerStrengthFactor;

		// Token: 0x04005FEB RID: 24555
		public float PerpendicularDeviationFactor;

		// Token: 0x04005FEC RID: 24556
		public float ReduceRandomnessAfter;

		// Token: 0x04005FED RID: 24557
		public float ForkGenerationThresholdAngleFraction;

		// Token: 0x04005FEE RID: 24558
		public float ForkReflectAngleMultiplier;

		// Token: 0x04005FEF RID: 24559
		public float ForkRotationStrengthMultiplier;

		// Token: 0x04005FF0 RID: 24560
		public float ForkStepSizeMultiplier;

		// Token: 0x04005FF1 RID: 24561
		public float ForkLengthMultiplier;

		// Token: 0x04005FF2 RID: 24562
		public int MaxForksPerBolt;

		// Token: 0x04005FF3 RID: 24563
		public int MaxForkDepth;

		// Token: 0x04005FF4 RID: 24564
		public FloatRange ForkProgressRange;

		// Token: 0x04005FF5 RID: 24565
		public static LightningGenerator StormLightning = new LightningGenerator
		{
			SourceRotationLimit = 0.34906587f,
			Length = 1000f,
			RotationStrength = 0.9f,
			StepSize = 8,
			Layers = 4,
			LayerStrengthFactor = 1.5f,
			PerpendicularDeviationFactor = 5f,
			ReduceRandomnessAfter = 0.8f,
			ForkGenerationThresholdAngleFraction = 0.65f,
			ForkReflectAngleMultiplier = 0.4f,
			ForkRotationStrengthMultiplier = 0.9f,
			ForkStepSizeMultiplier = 0.8f,
			ForkLengthMultiplier = 0.8f,
			MaxForksPerBolt = 2,
			MaxForkDepth = 2,
			ForkProgressRange = new FloatRange(0.3f, 0.8f),
			SolidTileCollision = true
		};

		// Token: 0x04005FF6 RID: 24566
		public static LightningGenerator LightningStrikeWeapon = new LightningGenerator
		{
			SourceRotationLimit = 0.08726647f,
			Length = 750f,
			RotationStrength = 0.9f,
			StepSize = 8,
			Layers = 4,
			LayerStrengthFactor = 1.5f,
			PerpendicularDeviationFactor = 5f,
			ReduceRandomnessAfter = 0.8f,
			ForkGenerationThresholdAngleFraction = 0.65f,
			ForkReflectAngleMultiplier = 0.4f,
			ForkRotationStrengthMultiplier = 0.9f,
			ForkStepSizeMultiplier = 0.8f,
			ForkLengthMultiplier = 0.8f,
			MaxForksPerBolt = 2,
			MaxForkDepth = 2,
			ForkProgressRange = new FloatRange(0.3f, 0.8f),
			SolidTileCollision = false
		};

		// Token: 0x02000513 RID: 1299
		public class Bolt
		{
			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x005B6D27 File Offset: 0x005B4F27
			public bool IsMainBolt
			{
				get
				{
					return this.forkDepth == 0;
				}
			}

			// Token: 0x04005FF7 RID: 24567
			public Vector2[] positions;

			// Token: 0x04005FF8 RID: 24568
			public float[] rotations;

			// Token: 0x04005FF9 RID: 24569
			public FloatRange progressRange;

			// Token: 0x04005FFA RID: 24570
			public int forkDepth;

			// Token: 0x04005FFB RID: 24571
			public bool collidedWithTile;
		}
	}
}
