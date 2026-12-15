using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x020003DB RID: 987
	public static class TorchID
	{
		// Token: 0x06002A74 RID: 10868 RVA: 0x00571664 File Offset: 0x0056F864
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

		// Token: 0x06002A75 RID: 10869 RVA: 0x00571910 File Offset: 0x0056FB10
		public static void TorchColor(int torchID, out float R, out float G, out float B)
		{
			if (torchID < 0 || torchID >= TorchID._lights.Length)
			{
				R = (G = (B = 0f));
				return;
			}
			TorchID._lights[torchID].GetRGB(out R, out G, out B);
		}

		// Token: 0x04002406 RID: 9222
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

		// Token: 0x04002407 RID: 9223
		private static TorchID.ITorchLightProvider[] _lights;

		// Token: 0x04002408 RID: 9224
		public const short Torch = 0;

		// Token: 0x04002409 RID: 9225
		public const short Blue = 1;

		// Token: 0x0400240A RID: 9226
		public const short Red = 2;

		// Token: 0x0400240B RID: 9227
		public const short Green = 3;

		// Token: 0x0400240C RID: 9228
		public const short Purple = 4;

		// Token: 0x0400240D RID: 9229
		public const short White = 5;

		// Token: 0x0400240E RID: 9230
		public const short Yellow = 6;

		// Token: 0x0400240F RID: 9231
		public const short Demon = 7;

		// Token: 0x04002410 RID: 9232
		public const short Cursed = 8;

		// Token: 0x04002411 RID: 9233
		public const short Ice = 9;

		// Token: 0x04002412 RID: 9234
		public const short Orange = 10;

		// Token: 0x04002413 RID: 9235
		public const short Ichor = 11;

		// Token: 0x04002414 RID: 9236
		public const short UltraBright = 12;

		// Token: 0x04002415 RID: 9237
		public const short Bone = 13;

		// Token: 0x04002416 RID: 9238
		public const short Rainbow = 14;

		// Token: 0x04002417 RID: 9239
		public const short Pink = 15;

		// Token: 0x04002418 RID: 9240
		public const short Desert = 16;

		// Token: 0x04002419 RID: 9241
		public const short Coral = 17;

		// Token: 0x0400241A RID: 9242
		public const short Corrupt = 18;

		// Token: 0x0400241B RID: 9243
		public const short Crimson = 19;

		// Token: 0x0400241C RID: 9244
		public const short Hallowed = 20;

		// Token: 0x0400241D RID: 9245
		public const short Jungle = 21;

		// Token: 0x0400241E RID: 9246
		public const short Mushroom = 22;

		// Token: 0x0400241F RID: 9247
		public const short Shimmer = 23;

		// Token: 0x04002420 RID: 9248
		public static readonly short Count = 24;

		// Token: 0x020003DC RID: 988
		public class Sets
		{
			// Token: 0x04002421 RID: 9249
			public static SetFactory Factory = new SetFactory((int)TorchID.Count);

			// Token: 0x04002422 RID: 9250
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

		// Token: 0x020003DD RID: 989
		private interface ITorchLightProvider
		{
			// Token: 0x06002A79 RID: 10873
			void GetRGB(out float r, out float g, out float b);
		}

		// Token: 0x020003DE RID: 990
		private struct ConstantTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x06002A7A RID: 10874 RVA: 0x0057199F File Offset: 0x0056FB9F
			public ConstantTorchLight(float Red, float Green, float Blue)
			{
				this.R = Red;
				this.G = Green;
				this.B = Blue;
			}

			// Token: 0x06002A7B RID: 10875 RVA: 0x005719B6 File Offset: 0x0056FBB6
			public void GetRGB(out float r, out float g, out float b)
			{
				r = this.R;
				g = this.G;
				b = this.B;
			}

			// Token: 0x04002423 RID: 9251
			public float R;

			// Token: 0x04002424 RID: 9252
			public float G;

			// Token: 0x04002425 RID: 9253
			public float B;
		}

		// Token: 0x020003DF RID: 991
		private struct DemonTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x06002A7C RID: 10876 RVA: 0x005719D0 File Offset: 0x0056FBD0
			public void GetRGB(out float r, out float g, out float b)
			{
				r = 0.5f * Main.demonTorch + (1f - Main.demonTorch);
				g = 0.3f;
				b = Main.demonTorch + 0.5f * (1f - Main.demonTorch);
			}
		}

		// Token: 0x020003E0 RID: 992
		private struct ShimmerTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x06002A7D RID: 10877 RVA: 0x00571A0C File Offset: 0x0056FC0C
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

		// Token: 0x020003E1 RID: 993
		private struct DiscoTorchLight : TorchID.ITorchLightProvider
		{
			// Token: 0x06002A7E RID: 10878 RVA: 0x00571A8C File Offset: 0x0056FC8C
			public void GetRGB(out float r, out float g, out float b)
			{
				r = (float)Main.DiscoR / 255f;
				g = (float)Main.DiscoG / 255f;
				b = (float)Main.DiscoB / 255f;
			}
		}
	}
}
