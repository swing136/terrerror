using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameInput;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200067C RID: 1660
	public abstract class UIDynamicItemCollection<TEntry> : UIDynamicItemCollection
	{
		// Token: 0x06003A6D RID: 14957 RVA: 0x00612D58 File Offset: 0x00610F58
		public UIDynamicItemCollection()
		{
			this.Width = new StyleDimension(0f, 1f);
			this.HAlign = 0.5f;
			this.UpdateSize();
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06003A6E RID: 14958 RVA: 0x00612DA7 File Offset: 0x00610FA7
		public int Count
		{
			get
			{
				return this._contents.Count;
			}
		}

		// Token: 0x06003A6F RID: 14959
		protected abstract Item GetItem(TEntry entry);

		// Token: 0x06003A70 RID: 14960 RVA: 0x00612DB4 File Offset: 0x00610FB4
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

		// Token: 0x06003A71 RID: 14961
		protected abstract void DrawSlot(SpriteBatch spriteBatch, TEntry entry, Vector2 pos, bool hovering);

		// Token: 0x06003A72 RID: 14962 RVA: 0x00612EE4 File Offset: 0x006110E4
		private Rectangle GetItemSlotHitbox(int startX, int startY, int startItemIndex, int i)
		{
			int num = i - startItemIndex;
			int num2 = num % this._itemsPerLine;
			int num3 = num / this._itemsPerLine;
			return new Rectangle(startX + num2 * 44, startY + num3 * 44, 44, 44);
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x00612F1C File Offset: 0x0061111C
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

		// Token: 0x06003A74 RID: 14964 RVA: 0x00612FF5 File Offset: 0x006111F5
		public override void Recalculate()
		{
			base.Recalculate();
			this.UpdateSize();
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x00613003 File Offset: 0x00611203
		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			if (base.IsMouseHovering)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x0061301F File Offset: 0x0061121F
		public void SetContentsToShow(List<TEntry> itemsToShow)
		{
			this._contents.Clear();
			this._contents.AddRange(itemsToShow);
			this.UpdateSize();
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x0061303E File Offset: 0x0061123E
		public int GetItemsPerLine()
		{
			return this._itemsPerLine;
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00613048 File Offset: 0x00611248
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

		// Token: 0x06003A79 RID: 14969 RVA: 0x006131D8 File Offset: 0x006113D8
		public void UpdateSize()
		{
			int num = base.GetDimensions().ToRectangle().Width / 44;
			this._itemsPerLine = num;
			int num2 = (int)Math.Ceiling((double)((float)this._contents.Count / (float)num));
			this.MinHeight.Set((float)(44 * num2), 0f);
		}

		// Token: 0x04006955 RID: 26965
		private List<TEntry> _contents = new List<TEntry>();

		// Token: 0x04006956 RID: 26966
		private int _itemsPerLine;

		// Token: 0x04006957 RID: 26967
		private const int sizePerEntryX = 44;

		// Token: 0x04006958 RID: 26968
		private const int sizePerEntryY = 44;

		// Token: 0x04006959 RID: 26969
		private List<SnapPoint> _dummySnapPoints = new List<SnapPoint>();
	}
}
