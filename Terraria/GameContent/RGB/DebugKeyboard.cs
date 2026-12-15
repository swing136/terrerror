using System;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x020005E7 RID: 1511
	internal class DebugKeyboard : RgbDevice
	{
		// Token: 0x060033D0 RID: 13264 RVA: 0x005DA0AE File Offset: 0x005D82AE
		private DebugKeyboard(Fragment fragment) : base(4, 6, fragment, new DeviceColorProfile())
		{
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x005DA0C0 File Offset: 0x005D82C0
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

		// Token: 0x060033D2 RID: 13266 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Present()
		{
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x005DA170 File Offset: 0x005D8370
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
