using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004A3 RID: 1187
	public class ItemTransferParticle : IPooledParticle, IParticle
	{
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06002C4D RID: 11341 RVA: 0x0059EF04 File Offset: 0x0059D104
		// (set) Token: 0x06002C4E RID: 11342 RVA: 0x0059EF0C File Offset: 0x0059D10C
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002C4F RID: 11343 RVA: 0x0059EF15 File Offset: 0x0059D115
		public ItemTransferParticle()
		{
			this._itemInstance = new Item();
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x0059EF28 File Offset: 0x0059D128
		public void Update(ref ParticleRendererSettings settings)
		{
			int num = this._lifeTimeCounted + 1;
			this._lifeTimeCounted = num;
			if (num >= this._lifeTimeTotal)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x0059EF58 File Offset: 0x0059D158
		public void Prepare(int itemType, int lifeTimeTotal, Vector2 startPosition, Vector2 endPosition, Vector2 offsetStart, Vector2 offsetEnd, bool transitionIn, bool fullbright, bool inInventory, int stack = 1)
		{
			this._itemInstance.SetDefaults(itemType, null);
			this._itemInstance.stack = stack;
			this._lifeTimeTotal = lifeTimeTotal;
			this.StartPosition = startPosition;
			this.StartOffset = offsetStart;
			this.EndPosition = endPosition;
			this.EndOffset = offsetEnd;
			this.TransitionIn = transitionIn;
			this.Fullbright = fullbright;
			this.InInventory = inInventory;
			Vector2 vector = (this.EndPosition - this.StartPosition).SafeNormalize(Vector2.UnitY).RotatedBy(1.5707963705062866, default(Vector2));
			bool flag = vector.Y < 0f;
			bool flag2 = vector.Y == 0f;
			if (!flag || (flag2 && Main.rand.Next(2) == 0))
			{
				vector *= -1f;
			}
			vector = new Vector2(0f, -1f);
			float scaleFactor = Vector2.Distance(this.EndPosition, this.StartPosition);
			this.BezierHelper1 = vector * scaleFactor + Main.rand.NextVector2Circular(32f, 32f);
			this.BezierHelper2 = -vector * scaleFactor + Main.rand.NextVector2Circular(32f, 32f);
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x0059F0A0 File Offset: 0x0059D2A0
		public void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
		{
			float num = (float)this._lifeTimeCounted / (float)this._lifeTimeTotal;
			float num2 = Utils.Remap(num, 0.1f, 0.5f, 0f, 0.85f, true);
			num2 = Utils.Remap(num, 0.5f, 0.9f, num2, 1f, true);
			Vector2 vector;
			Vector2.Hermite(ref this.StartPosition, ref this.BezierHelper1, ref this.EndPosition, ref this.BezierHelper2, num2, out vector);
			Vector2 value = Vector2.Zero;
			if (num <= 0.15f)
			{
				value = Vector2.Lerp(Vector2.Zero, this.StartOffset, num / 0.15f);
			}
			else if (num <= 0.5f)
			{
				value = Vector2.Lerp(this.StartOffset, this.EndOffset, (num - 0.15f) / 0.35f);
			}
			else if (num <= 0.85f)
			{
				value = this.EndOffset;
			}
			else
			{
				value = Vector2.Lerp(this.EndOffset, Vector2.Zero, Utils.Remap(num, 0.85f, 0.95f, 0f, 1f, true));
			}
			vector += value;
			float num3 = Utils.Remap(num, 0f, 0.15f, (float)(this.TransitionIn ? 0 : 1), 1f, true) * Utils.Remap(num, 0.85f, 0.95f, 1f, 0f, true);
			Color color = this.Fullbright ? Color.White : Lighting.GetColor(vector.ToTileCoordinates());
			int context = 31;
			int num4 = 32;
			if (this.InInventory)
			{
				num4 = 32;
				num3 = 1f;
				float num5 = num;
				num5 *= num5;
				vector = Vector2.Lerp(this.StartPosition - new Vector2(26f, 26f) * Main.inventoryScale, this.EndPosition - new Vector2(26f, 26f) * Main.inventoryScale, num5);
				context = 14;
			}
			if (this.InInventory)
			{
				ItemSlot.Draw(spritebatch, ref this._itemInstance, context, settings.AnchorPosition + vector, color);
				return;
			}
			ItemSlot.DrawItemIcon(this._itemInstance, context, Main.spriteBatch, settings.AnchorPosition + vector, this._itemInstance.scale * num3, (float)num4, color, 1f, false);
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x0059F2DA File Offset: 0x0059D4DA
		// (set) Token: 0x06002C54 RID: 11348 RVA: 0x0059F2E2 File Offset: 0x0059D4E2
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002C55 RID: 11349 RVA: 0x0059F2EB File Offset: 0x0059D4EB
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x0059F2F4 File Offset: 0x0059D4F4
		public virtual void FetchFromPool()
		{
			this._lifeTimeCounted = 0;
			this._lifeTimeTotal = 0;
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this.StartPosition = (this.EndPosition = (this.BezierHelper1 = (this.BezierHelper2 = Vector2.Zero)));
		}

		// Token: 0x04005D66 RID: 23910
		private Vector2 StartPosition;

		// Token: 0x04005D67 RID: 23911
		private Vector2 EndPosition;

		// Token: 0x04005D68 RID: 23912
		private Vector2 StartOffset;

		// Token: 0x04005D69 RID: 23913
		private Vector2 EndOffset;

		// Token: 0x04005D6A RID: 23914
		private Vector2 BezierHelper1;

		// Token: 0x04005D6B RID: 23915
		private Vector2 BezierHelper2;

		// Token: 0x04005D6C RID: 23916
		private bool TransitionIn;

		// Token: 0x04005D6D RID: 23917
		private bool Fullbright;

		// Token: 0x04005D6E RID: 23918
		private bool InInventory;

		// Token: 0x04005D6F RID: 23919
		private Item _itemInstance;

		// Token: 0x04005D70 RID: 23920
		private int _lifeTimeCounted;

		// Token: 0x04005D71 RID: 23921
		private int _lifeTimeTotal;
	}
}
