using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x020003D1 RID: 977
	public static class TorchID
	{
		// Token: 0x06002915 RID: 10517 RVA: 0x00565A4C File Offset: 0x00563C4C
		public static void Initialize()
		{
			TorchID.ITorchLightProvider[] array = new TorchID.ITorchLightProvider[(int)TorchID.Count];
			array[0] = new TorchID.ConstantTorchLight(1f, 0.95f, 0.8f);
			array[1] = new TorchID.ConstantTorchLight(0f, 0.1f, 1.3f);
			array[2] = new TorchID.ConstantTorchLight(1f, 0.1f, 0.1f);
			array[3] = new TorchID.ConstantTorchLight(0f, 1f, 0.1f);
			array[4] = new TorchID.ConstantTorchLight(0.9f, 0f, 0.9f);
			array[5] = new TorchID.ConstantTorchLight(1.4f, 1.4f, 1.4f);
			array[6] = new TorchID.ConstantTorchLight(0.9f, 0.9f, 0f);
			array[7] = default(TorchID.DemonTorchLight);
			array[8] = new TorchID.ConstantTorchLight(1f, 1.6f, 0.5f);
			array[9] = new TorchID.ConstantTorchLight(0.75f, 0.85f, 1.4f);
			array[10] = new TorchID.ConstantTorchLight(1f, 0.5f, 0f);
			array[11] = new TorchID.ConstantTorchLight(1.4f, 1.4f, 0.7f);
			array[12] = new TorchID.ConstantTorchLight(0.75f, 1.3499999f, 1.5f);
			array[13] = new TorchID.ConstantTorchLight(0.95f, 0.75f, 1.3f);
			array[14] = default(TorchID.DiscoTorchLight);
			array[15] = new TorchID.ConstantTorchLight(1f, 0f, 1f);
			array[16] = new TorchID.ConstantTorchLight(1.4f, 0.85f, 0.55f);
			array[17] = new TorchID.ConstantTorchLight(0.25f, 1.3f, 0.8f);
			array[18] = new TorchID.ConstantTorchLight(0.95f, 0.4f, 1.4f);
			array[19] = new TorchID.ConstantTorchLight(1.4f, 0.7f, 0.5f);
			array[20] = new TorchID.ConstantTorchLight(1.25f, 0.6f, 1.2f);
			array[21] = new TorchID.ConstantTorchLight(0.75f, 1.45f, 0.9f);
			array[22] = new TorchID.ConstantTorchLight(0.3f, 0.78f, 1.2f);
			array[23] = default(TorchID.ShimmerTorchLight);
			TorchID._lights = array;
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x00565CF8 File Offset: 0x00563EF8
		public static void TorchColor(int torchID, out float R, out float G, out float B)
		{
			if (torchID < 0 || torchID >= TorchID._lights.Length)
			{
				R = (G = (B = 0f));
				return;
			}
			TorchID._lights[torchID].GetRGB(out R, out G, out B);
		}

		// Token: 0x0400231B RID: 8987
		public static int[] Dust = new int[]
		{
			6,
			59,
			60,
			61,
			62,
			63,
			64,
			65,
			75,
			135,
			158,
			169,
			156,
			234,
			66,
			242,
			293,
			294,
			295,
			296,
			297,
			298,
			307,
			310
		};

		// Token: 0x0400231C RID: 8988
		private static TorchID.ITorchLightProvider[] _lights;

		// Token: 0x0400231D RID: 8989
		public const short Torch = 0;

		// Token: 0x0400231E RID: 8990
		public const short Blue = 1;

		// Token: 0x0400231F RID: 8991
		public const short Red = 2;

		// Token: 0x04002320 RID: 8992
		public const short Green = 3;

		// Token: 0x04002321 RID: 8993
		public const short Purple = 4;

		// Token: 0x04002322 RID: 8994
		public const short White = 5;

		// Token: 0x04002323 RID: 8995
		public const short Yellow = 6;

		// Token: 0x04002324 RID: 8996
		public const short Demon = 7;

		// Token: 0x04002325 RID: 8997
		public const short Cursed = 8;

		// Token: 0x04002326 RID: 8998
		public const short Ice = 9;

		// Token: 0x04002327 RID: 8999
		public const short Orange = 10;

		// Token: 0x04002328 RID: 9000
		public const short Ichor = 11;

		// Token: 0x04002329 RID: 9001
		public const short UltraBright = 12;

		// Token: 0x0400232A RID: 9002
		public const short Bone = 13;

		// Token: 0x0400232B RID: 9003
		public const short Rainbow = 14;

		// Token: 0x0400232C RID: 9004
		public const short Pink = 15;

		// Token: 0x0400232D RID: 9005
		public const short Desert = 16;

		// Token: 0x0400232E RID: 9006
		public const short Coral = 17;

		// Token: 0x0400232F RID: 9007
		public const short Corrupt = 18;

		// Token: 0x04002330 RID: 9008
		public const short Crimson = 19;

		// Token: 0x04002331 RID: 9009
		public const short Hallowed = 20;

		// Token: 0x04002332 RID: 9010
		public const short Jungle = 21;

		// Token: 0x04002333 RID: 9011
		public const short Mushroom = 22;

		// Token: 0x04002334 RID: 9012
		public const short Shimmer = 23;

		// Token: 0x04002335 RID: 9013
		public static readonly short Count = 24;

		// Token: 0x020003D2 RID: 978
		public class Sets
		{
			// Token: 0x04002336 RID: 9014
			public static SetFactory Factory = new SetFactory((int)TorchID.Count);

			// Token: 0x04002337 RID: 9015
			public static bool[] IsABiomeTorch = TorchID.Sets.Factory.CreateBoolSet(false, new int[]
			{
				0,
				18,
				19,
				20,
				21,
				23,
				13,
				7,
				9,
				22,
				16
			});
		}

		// Token: 0x020003D3 RID: 979
		private interface ITorchLightProvider
		{
			// Token: 0x0600291A RID: 10522
			void GetRGB(out float r, out float g, out float b);
		}

		// Token: 0x020003D4 RID: 980
		private struct ConstantTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x0600291B RID: 10523 RVA: 0x00565D87 File Offset: 0x00563F87
			public ConstantTorchLight(float Red, float Green, float Blue)
			{
				this.R = Red;
				this.G = Green;
				this.B = Blue;
			}

			// Token: 0x0600291C RID: 10524 RVA: 0x00565D9E File Offset: 0x00563F9E
			public void GetRGB(out float r, out float g, out float b)
			{
				r = this.R;
				g = this.G;
				b = this.B;
			}

			// Token: 0x04002338 RID: 9016
			public float R;

			// Token: 0x04002339 RID: 9017
			public float G;

			// Token: 0x0400233A RID: 9018
			public float B;
		}

		// Token: 0x020003D5 RID: 981
		private struct DemonTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x0600291D RID: 10525 RVA: 0x00565DB8 File Offset: 0x00563FB8
			public void GetRGB(out float r, out float g, out float b)
			{
				r = 0.5f * Main.demonTorch + (1f - Main.demonTorch);
				g = 0.3f;
				b = Main.demonTorch + 0.5f * (1f - Main.demonTorch);
			}
		}

		// Token: 0x020003D6 RID: 982
		private struct ShimmerTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x0600291E RID: 10526 RVA: 0x00565DF4 File Offset: 0x00563FF4
			public void GetRGB(out float r, out float g, out float b)
			{
				float num = 0.9f;
				float num2 = 0.9f;
				num += (float)(270 - (int)Main.mouseTextColor) / 900f;
				num2 += (float)(270 - (int)Main.mouseTextColor) / 125f;
				num = MathHelper.Clamp(num, 0f, 1f);
				num2 = MathHelper.Clamp(num2, 0f, 1f);
				r = num * 0.9f;
				g = num2 * 0.55f;
				b = num * 1.2f;
			}
		}

		// Token: 0x020003D7 RID: 983
		private struct DiscoTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x0600291F RID: 10527 RVA: 0x00565E74 File Offset: 0x00564074
			public void GetRGB(out float r, out float g, out float b)
			{
				r = (float)Main.DiscoR / 255f;
				g = (float)Main.DiscoG / 255f;
				b = (float)Main.DiscoB / 255f;
			}
		}
	}
}
