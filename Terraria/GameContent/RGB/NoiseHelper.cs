using System;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000616 RID: 1558
	public static class NoiseHelper
	{
		// Token: 0x06003482 RID: 13442 RVA: 0x005DC7FC File Offset: 0x005DA9FC
		private static float[] CreateStaticNoise(int length)
		{
			UnifiedRandom r = new UnifiedRandom(1);
			float[] array = new float[length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = r.NextFloat();
			}
			return array;
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x005DC830 File Offset: 0x005DAA30
		public static float GetDynamicNoise(int index, float currentTime)
		{
			float num = NoiseHelper.StaticNoise[index & 1023];
			float num2 = currentTime % 1f;
			return Math.Abs(Math.Abs(num - num2) - 0.5f) * 2f;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x005DC86A File Offset: 0x005DAA6A
		public static float GetStaticNoise(int index)
		{
			return NoiseHelper.StaticNoise[index & 1023];
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x005DC879 File Offset: 0x005DAA79
		public static float GetDynamicNoise(int x, int y, float currentTime)
		{
			return NoiseHelper.GetDynamicNoiseInternal(x, y, currentTime % 1f);
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x005DC889 File Offset: 0x005DAA89
		private static float GetDynamicNoiseInternal(int x, int y, float wrappedTime)
		{
			x &= 31;
			y &= 31;
			return Math.Abs(Math.Abs(NoiseHelper.StaticNoise[y * 32 + x] - wrappedTime) - 0.5f) * 2f;
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x005DC8BB File Offset: 0x005DAABB
		public static float GetStaticNoise(int x, int y)
		{
			x &= 31;
			y &= 31;
			return NoiseHelper.StaticNoise[y * 32 + x];
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x005DC8D8 File Offset: 0x005DAAD8
		public static float GetDynamicNoise(Vector2 position, float currentTime)
		{
			position *= 10f;
			currentTime %= 1f;
			Vector2 vector = new Vector2((float)Math.Floor((double)position.X), (float)Math.Floor((double)position.Y));
			Point point = new Point((int)vector.X, (int)vector.Y);
			Vector2 vector2 = new Vector2(position.X - vector.X, position.Y - vector.Y);
			float value = MathHelper.Lerp(NoiseHelper.GetDynamicNoiseInternal(point.X, point.Y, currentTime), NoiseHelper.GetDynamicNoiseInternal(point.X, point.Y + 1, currentTime), vector2.Y);
			float value2 = MathHelper.Lerp(NoiseHelper.GetDynamicNoiseInternal(point.X + 1, point.Y, currentTime), NoiseHelper.GetDynamicNoiseInternal(point.X + 1, point.Y + 1, currentTime), vector2.Y);
			return MathHelper.Lerp(value, value2, vector2.X);
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x005DC9C8 File Offset: 0x005DABC8
		public static float GetStaticNoise(Vector2 position)
		{
			position *= 10f;
			Vector2 vector = new Vector2((float)Math.Floor((double)position.X), (float)Math.Floor((double)position.Y));
			Point point = new Point((int)vector.X, (int)vector.Y);
			Vector2 vector2 = new Vector2(position.X - vector.X, position.Y - vector.Y);
			float value = MathHelper.Lerp(NoiseHelper.GetStaticNoise(point.X, point.Y), NoiseHelper.GetStaticNoise(point.X, point.Y + 1), vector2.Y);
			float value2 = MathHelper.Lerp(NoiseHelper.GetStaticNoise(point.X + 1, point.Y), NoiseHelper.GetStaticNoise(point.X + 1, point.Y + 1), vector2.Y);
			return MathHelper.Lerp(value, value2, vector2.X);
		}

		// Token: 0x040064BD RID: 25789
		private const int RANDOM_SEED = 1;

		// Token: 0x040064BE RID: 25790
		private const int NOISE_2D_SIZE = 32;

		// Token: 0x040064BF RID: 25791
		private const int NOISE_2D_SIZE_MASK = 31;

		// Token: 0x040064C0 RID: 25792
		private const int NOISE_SIZE_MASK = 1023;

		// Token: 0x040064C1 RID: 25793
		private static readonly float[] StaticNoise = NoiseHelper.CreateStaticNoise(1024);
	}
}
