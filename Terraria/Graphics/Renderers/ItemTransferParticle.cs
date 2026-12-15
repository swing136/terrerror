using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B6 RID: 1206
	public class ItemTransferParticle : IPooledParticle, IParticle
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x005AB9F8 File Offset: 0x005A9BF8
		// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x005ABA00 File Offset: 0x005A9C00
		public bool ShouldBeRemovedFromRenderer { get; private set; }

		// Token: 0x06002DC9 RID: 11721 RVA: 0x005ABA09 File Offset: 0x005A9C09
		public ItemTransferParticle()
		{
			this._itemInstance = new Item();
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x005ABA1C File Offset: 0x005A9C1C
		public void Update(ref ParticleRendererSettings settings)
		{
			int num = this._lifeTimeCounted + 1;
			this._lifeTimeCounted = num;
			if (num >= this._lifeTimeTotal)
			{
				this.ShouldBeRemovedFromRenderer = true;
			}
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x005ABA4C File Offset: 0x005A9C4C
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

		// Token: 0x06002DCC RID: 11724 RVA: 0x005ABB94 File Offset: 0x005A9D94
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

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x005ABDCE File Offset: 0x005A9FCE
		// (set) Token: 0x06002DCE RID: 11726 RVA: 0x005ABDD6 File Offset: 0x005A9FD6
		public bool IsRestingInPool { get; private set; }

		// Token: 0x06002DCF RID: 11727 RVA: 0x005ABDDF File Offset: 0x005A9FDF
		public void RestInPool()
		{
			this.IsRestingInPool = true;
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x005ABDE8 File Offset: 0x005A9FE8
		public virtual void FetchFromPool()
		{
			this._lifeTimeCounted = 0;
			this._lifeTimeTotal = 0;
			this.IsRestingInPool = false;
			this.ShouldBeRemovedFromRenderer = false;
			this.StartPosition = (this.EndPosition = (this.BezierHelper1 = (this.BezierHelper2 = Vector2.Zero)));
		}

		// Token: 0x04005E6B RID: 24171
		private Vector2 StartPosition;

		// Token: 0x04005E6C RID: 24172
		private Vector2 EndPosition;

		// Token: 0x04005E6D RID: 24173
		private Vector2 StartOffset;

		// Token: 0x04005E6E RID: 24174
		private Vector2 EndOffset;

		// Token: 0x04005E6F RID: 24175
		private Vector2 BezierHelper1;

		// Token: 0x04005E70 RID: 24176
		private Vector2 BezierHelper2;

		// Token: 0x04005E71 RID: 24177
		private bool TransitionIn;

		// Token: 0x04005E72 RID: 24178
		private bool Fullbright;

		// Token: 0x04005E73 RID: 24179
		private bool InInventory;

		// Token: 0x04005E74 RID: 24180
		private Item _itemInstance;

		// Token: 0x04005E75 RID: 24181
		private int _lifeTimeCounted;

		// Token: 0x04005E76 RID: 24182
		private int _lifeTimeTotal;
	}
}
