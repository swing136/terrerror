using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000493 RID: 1171
	public class SkyManager : EffectManager<CustomSky>
	{
		// Token: 0x06002BF3 RID: 11251 RVA: 0x0059C198 File Offset: 0x0059A398
		public void Reset()
		{
			foreach (CustomSky customSky in this._effects.Values)
			{
				customSky.Reset();
			}
			this._activeSkies.Clear();
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x0059C1F8 File Offset: 0x0059A3F8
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

		// Token: 0x06002BF5 RID: 11253 RVA: 0x0059C257 File Offset: 0x0059A457
		public void Draw(SpriteBatch spriteBatch)
		{
			this.DrawDepthRange(spriteBatch, float.MinValue, float.MaxValue);
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x0059C26A File Offset: 0x0059A46A
		public void DrawToDepth(SpriteBatch spriteBatch, float minDepth)
		{
			if (this._lastDepth <= minDepth)
			{
				return;
			}
			this.DrawDepthRange(spriteBatch, minDepth, this._lastDepth);
			this._lastDepth = minDepth;
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x0059C28C File Offset: 0x0059A48C
		public void DrawDepthRange(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			foreach (CustomSky customSky in this._activeSkies)
			{
				customSky.Draw(spriteBatch, minDepth, maxDepth);
			}
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x0059C2E0 File Offset: 0x0059A4E0
		public void DrawRemainingDepth(SpriteBatch spriteBatch)
		{
			this.DrawDepthRange(spriteBatch, float.MinValue, this._lastDepth);
			this._lastDepth = float.MinValue;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x0059C2FF File Offset: 0x0059A4FF
		public void ResetDepthTracker()
		{
			this._lastDepth = float.MaxValue;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x0059C30C File Offset: 0x0059A50C
		public void SetStartingDepth(float depth)
		{
			this._lastDepth = depth;
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x0059C315 File Offset: 0x0059A515
		public override void OnActivate(CustomSky effect, Vector2 position)
		{
			this._activeSkies.Remove(effect);
			this._activeSkies.AddLast(effect);
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x0059C334 File Offset: 0x0059A534
		public Color ProcessTileColor(Color color)
		{
			foreach (CustomSky customSky in this._activeSkies)
			{
				color = customSky.OnTileColor(color);
			}
			return color;
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x0059C388 File Offset: 0x0059A588
		public float ProcessCloudAlpha()
		{
			float num = 1f;
			foreach (CustomSky customSky in this._activeSkies)
			{
				num *= customSky.GetCloudAlpha();
			}
			return MathHelper.Clamp(num, 0f, 1f);
		}

		// Token: 0x04005D1D RID: 23837
		public static SkyManager Instance = new SkyManager();

		// Token: 0x04005D1E RID: 23838
		private float _lastDepth;

		// Token: 0x04005D1F RID: 23839
		private LinkedList<CustomSky> _activeSkies = new LinkedList<CustomSky>();
	}
}
