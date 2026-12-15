using System;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000736 RID: 1846
	internal class DebugKeyboard : RgbDevice
	{
		// Token: 0x06003E90 RID: 16016 RVA: 0x0062E2B6 File Offset: 0x0062C4B6
		private DebugKeyboard(Fragment fragment) : base(4, 6, fragment, new DeviceColorProfile())
		{
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x0062E2C8 File Offset: 0x0062C4C8
		public static DebugKeyboard Create()
		{
			int num = 400;
			int num2 = 100;
			Point[] array = new Point[num * num2];
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					array[i * num + j] = new Point(j / 10, i / 10);
				}
			}
			Vector2[] array2 = new Vector2[num * num2];
			for (int k = 0; k < num2; k++)
			{
				for (int l = 0; l < num; l++)
				{
					array2[k * num + l] = new Vector2((float)l / (float)num2, (float)k / (float)num2);
				}
			}
			return new DebugKeyboard(Fragment.FromCustom(array, array2));
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Present()
		{
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x0062E378 File Offset: 0x0062C578
		public override void DebugDraw(IDebugDrawer drawer, Vector2 position, float scale)
		{
			for (int i = 0; i < base.LedCount; i++)
			{
				Vector2 ledCanvasPosition = base.GetLedCanvasPosition(i);
				drawer.DrawSquare(new Vector4(ledCanvasPosition * scale + position, scale / 100f, scale / 100f), new Color(base.GetUnprocessedLedColor(i)));
			}
		}
	}
}
