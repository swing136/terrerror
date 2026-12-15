using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameInput;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200083B RID: 2107
	public abstract class UIDynamicItemCollection<TEntry> : UIDynamicItemCollection
	{
		// Token: 0x060041E1 RID: 16865 RVA: 0x0063C388 File Offset: 0x0063A588
		public UIDynamicItemCollection()
		{
			this.Width = new StyleDimension(0f, 1f);
			this.HAlign = 0.5f;
			this.UpdateSize();
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060041E2 RID: 16866 RVA: 0x0063C3D7 File Offset: 0x0063A5D7
		public int Count
		{
			get
			{
				return this._contents.Count;
			}
		}

		// Token: 0x060041E3 RID: 16867
		protected abstract Item GetItem(TEntry entry);

		// Token: 0x060041E4 RID: 16868 RVA: 0x0063C3E4 File Offset: 0x0063A5E4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			Main.inventoryScale = 0.84615386f;
			int startX;
			int startY;
			int num;
			int num2;
			this.GetGridParameters(out startX, out startY, out num, out num2);
			int num3 = this._itemsPerLine;
			Point value = UserInterface.ActiveInstance.MousePosition.ToPoint();
			for (int i = num; i < num2; i++)
			{
				TEntry entry = this._contents[i];
				Rectangle itemSlotHitbox = this.GetItemSlotHitbox(startX, startY, num, i);
				if (TextureAssets.Item[this.GetItem(entry).type].State == null)
				{
					num3--;
				}
				bool hovering = base.IsMouseHovering && itemSlotHitbox.Contains(value) && !PlayerInput.IgnoreMouseInterface;
				this.DrawSlot(spriteBatch, entry, itemSlotHitbox.TopLeft(), hovering);
				if (num3 <= 0)
				{
					break;
				}
			}
			int num4 = 0;
			while (num4 < this._contents.Count && num3 > 0)
			{
				Item item = this.GetItem(this._contents[(num4 + num2) % this._contents.Count]);
				if (TextureAssets.Item[item.type].State == null)
				{
					Main.instance.LoadItem(item.type);
					num3 -= 4;
				}
				num4++;
			}
		}

		// Token: 0x060041E5 RID: 16869
		protected abstract void DrawSlot(SpriteBatch spriteBatch, TEntry entry, Vector2 pos, bool hovering);

		// Token: 0x060041E6 RID: 16870 RVA: 0x0063C514 File Offset: 0x0063A714
		private Rectangle GetItemSlotHitbox(int startX, int startY, int startItemIndex, int i)
		{
			int num = i - startItemIndex;
			int num2 = num % this._itemsPerLine;
			int num3 = num / this._itemsPerLine;
			return new Rectangle(startX + num2 * 44, startY + num3 * 44, 44, 44);
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x0063C54C File Offset: 0x0063A74C
		private void GetGridParameters(out int startX, out int startY, out int startItemIndex, out int endItemIndex)
		{
			Rectangle rectangle = base.GetDimensions().ToRectangle();
			Rectangle viewCullingArea = base.Parent.GetViewCullingArea();
			int x = rectangle.Center.X;
			startX = x - (int)((float)(44 * this._itemsPerLine) * 0.5f);
			startY = rectangle.Top;
			startItemIndex = 0;
			endItemIndex = this._contents.Count;
			int num = (Math.Min(viewCullingArea.Top, rectangle.Top) - viewCullingArea.Top) / 44;
			startY += -num * 44;
			startItemIndex += -num * this._itemsPerLine;
			int num2 = (int)Math.Ceiling((double)((float)viewCullingArea.Height / 44f)) * this._itemsPerLine;
			if (endItemIndex > num2 + startItemIndex + this._itemsPerLine)
			{
				endItemIndex = num2 + startItemIndex + this._itemsPerLine;
			}
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x0063C625 File Offset: 0x0063A825
		public override void Recalculate()
		{
			base.Recalculate();
			this.UpdateSize();
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x0063C633 File Offset: 0x0063A833
		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			if (base.IsMouseHovering)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x0063C64F File Offset: 0x0063A84F
		public void SetContentsToShow(List<TEntry> itemsToShow)
		{
			this._contents.Clear();
			this._contents.AddRange(itemsToShow);
			this.UpdateSize();
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x0063C66E File Offset: 0x0063A86E
		public int GetItemsPerLine()
		{
			return this._itemsPerLine;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x0063C678 File Offset: 0x0063A878
		public override List<SnapPoint> GetSnapPoints()
		{
			List<SnapPoint> list = new List<SnapPoint>();
			int startX;
			int startY;
			int num;
			int num2;
			this.GetGridParameters(out startX, out startY, out num, out num2);
			Rectangle viewCullingArea = base.Parent.GetViewCullingArea();
			int num3 = num2 - num;
			while (this._dummySnapPoints.Count < num3)
			{
				this._dummySnapPoints.Add(new SnapPoint("DynamicItemCollectionSlot", 0, Vector2.Zero, Vector2.Zero));
			}
			int num4 = 0;
			Vector2 value = base.GetDimensions().Position();
			Vector2 vector = TextureAssets.InventoryBack.Size() * Main.inventoryScale;
			viewCullingArea.Y += (int)(vector.Y * 0.25f);
			viewCullingArea.Height -= (int)(vector.Y * 0.25f);
			for (int i = num; i < num2; i++)
			{
				Vector2 vector2 = this.GetItemSlotHitbox(startX, startY, num, i).TopLeft() + vector * 0.75f;
				if (viewCullingArea.Contains(vector2.ToPoint()))
				{
					SnapPoint snapPoint = this._dummySnapPoints[num4];
					snapPoint.ThisIsAHackThatChangesTheSnapPointsInfo(Vector2.Zero, vector2 - value, i);
					snapPoint.Calculate(this);
					num4++;
					list.Add(snapPoint);
				}
			}
			foreach (UIElement uielement in this.Elements)
			{
				list.AddRange(uielement.GetSnapPoints());
			}
			return list;
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x0063C808 File Offset: 0x0063AA08
		public void UpdateSize()
		{
			int num = base.GetDimensions().ToRectangle().Width / 44;
			this._itemsPerLine = num;
			int num2 = (int)Math.Ceiling((double)((float)this._contents.Count / (float)num));
			this.MinHeight.Set((float)(44 * num2), 0f);
		}

		// Token: 0x04006D3A RID: 27962
		private List<TEntry> _contents = new List<TEntry>();

		// Token: 0x04006D3B RID: 27963
		private int _itemsPerLine;

		// Token: 0x04006D3C RID: 27964
		private const int sizePerEntryX = 44;

		// Token: 0x04006D3D RID: 27965
		private const int sizePerEntryY = 44;

		// Token: 0x04006D3E RID: 27966
		private List<SnapPoint> _dummySnapPoints = new List<SnapPoint>();
	}
}
