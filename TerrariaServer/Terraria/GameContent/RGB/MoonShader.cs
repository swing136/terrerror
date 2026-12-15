using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;

namespace Terraria.GameContent.RGB
{
	// Token: 0x02000744 RID: 1860
	public class MoonShader : ChromaShader
	{
		// Token: 0x06003EB7 RID: 16055 RVA: 0x0062F4C8 File Offset: 0x0062D6C8
		public MoonShader(Color skyColor, Color moonRingColor, Color moonCoreColor) : this(skyColor, moonRingColor, moonCoreColor, Color.White)
		{
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x0062F4D8 File Offset: 0x0062D6D8
		public MoonShader(Color skyColor, Color moonColor) : this(skyColor, moonColor, moonColor)
		{
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x0062F4E3 File Offset: 0x0062D6E3
		public MoonShader(Color skyColor, Color moonRingColor, Color moonCoreColor, Color cloudColor)
		{
			this._skyColor = skyColor.ToVector4();
			this._moonRingColor = moonRingColor.ToVector4();
			this._moonCoreColor = moonCoreColor.ToVector4();
			this._cloudColor = cloudColor.ToVector4();
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x0062F51F File Offset: 0x0062D71F
		public override void Update(float elapsedTime)
		{
			if (Main.dayTime)
			{
				this._progress = (float)(Main.time / 54000.0);
				return;
			}
			this._progress = (float)(Main.time / 32400.0);
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x0062F558 File Offset: 0x0062D758
		[RgbProcessor(new EffectDetailLevel[]
		{
			0
		})]
		private void ProcessLowDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			for (int i = 0; i < fragment.Count; i++)
			{
				float num = NoiseHelper.GetDynamicNoise(fragment.GetCanvasPositionOfIndex(i) * new Vector2(0.1f, 0.5f) + new Vector2(time * 0.02f, 0f), time / 40f);
				num = (float)Math.Sqrt((double)Math.Max(0f, 1f - 2f * num));
				Vector4 vector = Vector4.Lerp(this._skyColor, this._cloudColor, num * 0.1f);
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x0062F5FC File Offset: 0x0062D7FC
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			if (device.Type != null && device.Type != 6)
			{
				this.ProcessLowDetail(device, fragment, quality, time);
				return;
			}
			Vector2 value = new Vector2(2f, 0.5f);
			Vector2 value2 = new Vector2(2.5f, 1f);
			float num = this._progress * 3.1415927f + 3.1415927f;
			Vector2 value3 = new Vector2((float)Math.Cos((double)num), (float)Math.Sin((double)num)) * value2 + value;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				float num2 = NoiseHelper.GetDynamicNoise(canvasPositionOfIndex * new Vector2(0.1f, 0.5f) + new Vector2(time * 0.02f, 0f), time / 40f);
				num2 = (float)Math.Sqrt((double)Math.Max(0f, 1f - 2f * num2));
				float num3 = (canvasPositionOfIndex - value3).Length();
				Vector4 vector = Vector4.Lerp(this._skyColor, this._cloudColor, num2 * 0.15f);
				if (num3 < 0.8f)
				{
					vector = Vector4.Lerp(this._moonRingColor, this._moonCoreColor, Math.Min(0.1f, 0.8f - num3) / 0.1f);
				}
				else if (num3 < 1f)
				{
					vector = Vector4.Lerp(vector, this._moonRingColor, Math.Min(0.2f, 1f - num3) / 0.2f);
				}
				fragment.SetColor(i, vector);
			}
		}

		// Token: 0x04006C78 RID: 27768
		private readonly Vector4 _moonCoreColor;

		// Token: 0x04006C79 RID: 27769
		private readonly Vector4 _moonRingColor;

		// Token: 0x04006C7A RID: 27770
		private readonly Vector4 _skyColor;

		// Token: 0x04006C7B RID: 27771
		private readonly Vector4 _cloudColor;

		// Token: 0x04006C7C RID: 27772
		private float _progress;
	}
}
