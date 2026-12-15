using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;
using Terraria.Utilities;

namespace Terraria.GameContent.RGB
{
	// Token: 0x0200073B RID: 1851
	public class EyeballShader : ChromaShader
	{
		// Token: 0x06003E9F RID: 16031 RVA: 0x0062E828 File Offset: 0x0062CA28
		public EyeballShader(bool isSpawning)
		{
			this._isSpawning = isSpawning;
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x0062E87C File Offset: 0x0062CA7C
		public override void Update(float elapsedTime)
		{
			this.UpdateEyelid(elapsedTime);
			bool flag = this._timeUntilPupilMove <= 0f;
			this._pupilOffset = (this._targetOffset + this._pupilOffset) * 0.5f;
			this._timeUntilPupilMove -= elapsedTime;
			if (flag)
			{
				float num = (float)this._random.NextDouble() * 6.2831855f;
				float scaleFactor;
				if (this._isSpawning)
				{
					this._timeUntilPupilMove = (float)this._random.NextDouble() * 0.4f + 0.3f;
					scaleFactor = (float)this._random.NextDouble() * 0.7f;
				}
				else
				{
					this._timeUntilPupilMove = (float)this._random.NextDouble() * 0.4f + 0.6f;
					scaleFactor = (float)this._random.NextDouble() * 0.3f;
				}
				this._targetOffset = new Vector2((float)Math.Cos((double)num), (float)Math.Sin((double)num)) * scaleFactor;
			}
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x0062E974 File Offset: 0x0062CB74
		private void UpdateEyelid(float elapsedTime)
		{
			float num = 0.5f;
			float num2 = 6f;
			if (this._isSpawning)
			{
				if (NPC.MoonLordCountdown >= NPC.MaxMoonLordCountdown - 10)
				{
					this._eyelidStateTime = 0f;
					this._eyelidState = EyeballShader.EyelidState.Closed;
				}
				num = (float)NPC.MoonLordCountdown / (float)NPC.MaxMoonLordCountdown * 10f + 0.5f;
				num2 = 2f;
			}
			this._eyelidStateTime += elapsedTime;
			switch (this._eyelidState)
			{
			case EyeballShader.EyelidState.Closed:
				this._eyelidProgress = 0f;
				if (this._eyelidStateTime > num)
				{
					this._eyelidStateTime = 0f;
					this._eyelidState = EyeballShader.EyelidState.Opening;
					return;
				}
				break;
			case EyeballShader.EyelidState.Opening:
				this._eyelidProgress = this._eyelidStateTime / 0.4f;
				if (this._eyelidStateTime > 0.4f)
				{
					this._eyelidStateTime = 0f;
					this._eyelidState = EyeballShader.EyelidState.Open;
					return;
				}
				break;
			case EyeballShader.EyelidState.Open:
				this._eyelidProgress = 1f;
				if (this._eyelidStateTime > num2)
				{
					this._eyelidStateTime = 0f;
					this._eyelidState = EyeballShader.EyelidState.Closing;
					return;
				}
				break;
			case EyeballShader.EyelidState.Closing:
				this._eyelidProgress = 1f - this._eyelidStateTime / 0.4f;
				if (this._eyelidStateTime > 0.4f)
				{
					this._eyelidStateTime = 0f;
					this._eyelidState = EyeballShader.EyelidState.Closed;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x0062EABC File Offset: 0x0062CCBC
		[RgbProcessor(new EffectDetailLevel[]
		{
			1
		})]
		private void ProcessHighDetail(RgbDevice device, Fragment fragment, EffectDetailLevel quality, float time)
		{
			Vector2 vector = new Vector2(1.5f, 0.5f);
			Vector2 value = vector + this._pupilOffset;
			for (int i = 0; i < fragment.Count; i++)
			{
				Vector2 canvasPositionOfIndex = fragment.GetCanvasPositionOfIndex(i);
				Vector2 vector2 = canvasPositionOfIndex - vector;
				Vector4 vector3 = Vector4.One;
				float num = (value - canvasPositionOfIndex).Length();
				for (int j = 1; j < EyeballShader.Rings.Length; j++)
				{
					EyeballShader.Ring ring = EyeballShader.Rings[j];
					EyeballShader.Ring ring2 = EyeballShader.Rings[j - 1];
					if (num < ring.Distance)
					{
						vector3 = Vector4.Lerp(ring2.Color, ring.Color, (num - ring2.Distance) / (ring.Distance - ring2.Distance));
						break;
					}
				}
				float num2 = (float)Math.Sqrt((double)(1f - 0.4f * vector2.Y * vector2.Y)) * 5f;
				float num3 = Math.Abs(vector2.X) - num2 * (1.1f * this._eyelidProgress - 0.1f);
				if (num3 > 0f)
				{
					vector3 = Vector4.Lerp(vector3, this._eyelidColor, Math.Min(1f, num3 * 10f));
				}
				fragment.SetColor(i, vector3);
			}
		}

		// Token: 0x04006C57 RID: 27735
		private static readonly EyeballShader.Ring[] Rings = new EyeballShader.Ring[]
		{
			new EyeballShader.Ring(Color.Black.ToVector4(), 0f),
			new EyeballShader.Ring(Color.Black.ToVector4(), 0.4f),
			new EyeballShader.Ring(new Color(17, 220, 237).ToVector4(), 0.5f),
			new EyeballShader.Ring(new Color(17, 120, 237).ToVector4(), 0.6f),
			new EyeballShader.Ring(Vector4.One, 0.65f)
		};

		// Token: 0x04006C58 RID: 27736
		private readonly Vector4 _eyelidColor = new Color(108, 110, 75).ToVector4();

		// Token: 0x04006C59 RID: 27737
		private float _eyelidProgress;

		// Token: 0x04006C5A RID: 27738
		private Vector2 _pupilOffset = Vector2.Zero;

		// Token: 0x04006C5B RID: 27739
		private Vector2 _targetOffset = Vector2.Zero;

		// Token: 0x04006C5C RID: 27740
		private readonly UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04006C5D RID: 27741
		private float _timeUntilPupilMove;

		// Token: 0x04006C5E RID: 27742
		private float _eyelidStateTime;

		// Token: 0x04006C5F RID: 27743
		private readonly bool _isSpawning;

		// Token: 0x04006C60 RID: 27744
		private EyeballShader.EyelidState _eyelidState;

		// Token: 0x0200073C RID: 1852
		private struct Ring
		{
			// Token: 0x06003EA4 RID: 16036 RVA: 0x0062ECD7 File Offset: 0x0062CED7
			public Ring(Vector4 color, float distance)
			{
				this.Color = color;
				this.Distance = distance;
			}

			// Token: 0x04006C61 RID: 27745
			public readonly Vector4 Color;

			// Token: 0x04006C62 RID: 27746
			public readonly float Distance;
		}

		// Token: 0x0200073D RID: 1853
		private enum EyelidState
		{
			// Token: 0x04006C64 RID: 27748
			Closed,
			// Token: 0x04006C65 RID: 27749
			Opening,
			// Token: 0x04006C66 RID: 27750
			Open,
			// Token: 0x04006C67 RID: 27751
			Closing
		}
	}
}
