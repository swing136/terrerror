using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048A RID: 1162
	public class SkyManager : EffectManager<CustomSky>
	{
		// Token: 0x06002CD4 RID: 11476 RVA: 0x0059EEC8 File Offset: 0x0059D0C8
		public void Reset()
		{
			foreach (CustomSky customSky in this._effects.Values)
			{
				customSky.Reset();
			}
			this._activeSkies.Clear();
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x0059EF28 File Offset: 0x0059D128
		public void Update(GameTime gameTime)
		{
			int num = Main.dayRate;
			if (num < 1)
			{
				num = 1;
			}
			for (int i = 0; i < num; i++)
			{
				LinkedListNode<CustomSky> next;
				for (LinkedListNode<CustomSky> linkedListNode = this._activeSkies.First; linkedListNode != null; linkedListNode = next)
				{
					CustomSky value = linkedListNode.Value;
					next = linkedListNode.Next;
					value.Update(gameTime);
					if (!value.IsActive())
					{
						this._activeSkies.Remove(linkedListNode);
					}
				}
			}
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x0059EF87 File Offset: 0x0059D187
		public void Draw(SpriteBatch spriteBatch)
		{
			this.DrawDepthRange(spriteBatch, float.MinValue, float.MaxValue);
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x0059EF9A File Offset: 0x0059D19A
		public void DrawToDepth(SpriteBatch spriteBatch, float minDepth)
		{
			if (this._lastDepth <= minDepth)
			{
				return;
			}
			this.DrawDepthRange(spriteBatch, minDepth, this._lastDepth);
			this._lastDepth = minDepth;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x0059EFBC File Offset: 0x0059D1BC
		public void DrawDepthRange(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			foreach (CustomSky customSky in this._activeSkies)
			{
				customSky.Draw(spriteBatch, minDepth, maxDepth);
			}
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x0059F010 File Offset: 0x0059D210
		public void DrawRemainingDepth(SpriteBatch spriteBatch)
		{
			this.DrawDepthRange(spriteBatch, float.MinValue, this._lastDepth);
			this._lastDepth = float.MinValue;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x0059F02F File Offset: 0x0059D22F
		public void ResetDepthTracker()
		{
			this._lastDepth = float.MaxValue;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x0059F03C File Offset: 0x0059D23C
		public void SetStartingDepth(float depth)
		{
			this._lastDepth = depth;
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x0059F045 File Offset: 0x0059D245
		public override void OnActivate(CustomSky effect, Vector2 position)
		{
			this._activeSkies.Remove(effect);
			this._activeSkies.AddLast(effect);
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x0059F064 File Offset: 0x0059D264
		public Color ProcessTileColor(Color color)
		{
			foreach (CustomSky customSky in this._activeSkies)
			{
				color = customSky.OnTileColor(color);
			}
			return color;
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x0059F0B8 File Offset: 0x0059D2B8
		public float ProcessCloudAlpha()
		{
			float num = 1f;
			foreach (CustomSky customSky in this._activeSkies)
			{
				num *= customSky.GetCloudAlpha();
			}
			return MathHelper.Clamp(num, 0f, 1f);
		}

		// Token: 0x04005D87 RID: 23943
		public static SkyManager Instance = new SkyManager();

		// Token: 0x04005D88 RID: 23944
		private float _lastDepth;

		// Token: 0x04005D89 RID: 23945
		private LinkedList<CustomSky> _activeSkies = new LinkedList<CustomSky>();
	}
}
