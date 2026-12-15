using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000739 RID: 1849
	public class DrowningShader : ChromaShader
	{
		// Token: 0x06003E99 RID: 16025 RVA: 0x0062E5D0 File Offset: 0x0062C7D0
		public override void Update(float elapsedTime)
		{
			Player player = Main.player[Main.myPlayer];
			this._breath = (float)(player.breath * player.breathCDMax - player.breathCD) / (float)(player.breathMax * player.breathCDMax);
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x0062E614 File Offset: 0x0062C814
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		}, IsTransparent = true)]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				fragment.GetCanvasPositionOfIndex(i);
				Vector4 vector = new Vector4(0f, 0f, 1f, 1f - this._breath);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x0062E664 File Offset: 0x0062C864
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		}, IsTransparent = true)]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			float num = this._breath * 1.2f - 0.1f;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector4 zero = Vector4.Zero;
				if (canvasPositionOfIndex.Y > num)
				{
					zero = new Vector4(0f, 0f, 1f, MathHelper.Clamp((canvasPositionOfIndex.Y - num) * 5f, 0f, 1f));
				}
				fragment.SetColor(i, zero);
			}
		}

		// Token: 0x04006C53 RID: 27731
		private float _breath = 1f;
	}
}
