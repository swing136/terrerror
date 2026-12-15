using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameInput;
using Terraria.Testing;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x020007FF RID: 2047
	public struct UIGamepadHelper
	{
		// Token: 0x06003F3C RID: 16188 RVA: 0x00624468 File Offset: 0x00622668
		public UILinkPoint[,] CreateUILinkPointGrid(ref int currentID, List<SnapPoint> pointsForGrid, int pointsPerLine, UILinkPoint topLinkPoint, UILinkPoint leftLinkPoint, UILinkPoint rightLinkPoint, UILinkPoint bottomLinkPoint)
		{
			int num = (int)Math.Ceiling((double)((float)pointsForGrid.Count / (float)pointsPerLine));
			UILinkPoint[,] array = new UILinkPoint[pointsPerLine, num];
			for (int i = 0; i < pointsForGrid.Count; i++)
			{
				int num2 = i % pointsPerLine;
				int num3 = i / pointsPerLine;
				UILinkPoint[,] array2 = array;
				int num4 = num2;
				int num5 = num3;
				int num6 = currentID;
				currentID = num6 + 1;
				array2[num4, num5] = this.MakeLinkPointFromSnapPoint(num6, pointsForGrid[i]);
			}
			for (int j = 0; j < array.GetLength(0); j++)
			{
				for (int k = 0; k < array.GetLength(1); k++)
				{
					UILinkPoint uilinkPoint = array[j, k];
					if (uilinkPoint != null)
					{
						if (j < array.GetLength(0) - 1)
						{
							UILinkPoint uilinkPoint2 = array[j + 1, k];
							if (uilinkPoint2 != null)
							{
								this.PairLeftRight(uilinkPoint, uilinkPoint2);
							}
						}
						if (k < array.GetLength(1) - 1)
						{
							UILinkPoint uilinkPoint3 = array[j, k + 1];
							if (uilinkPoint3 != null)
							{
								this.PairUpDown(uilinkPoint, uilinkPoint3);
							}
						}
						if (leftLinkPoint != null && j == 0)
						{
							uilinkPoint.Left = leftLinkPoint.ID;
						}
						if (topLinkPoint != null && k == 0)
						{
							uilinkPoint.Up = topLinkPoint.ID;
						}
						if (rightLinkPoint != null && j == pointsPerLine - 1)
						{
							uilinkPoint.Right = rightLinkPoint.ID;
						}
						if (bottomLinkPoint != null && k == num - 1)
						{
							uilinkPoint.Down = bottomLinkPoint.ID;
						}
					}
				}
			}
			return array;
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x006245C8 File Offset: 0x006227C8
		public void LinkVerticalStrips(UILinkPoint[] stripOnLeft, UILinkPoint[] stripOnRight, int leftStripStartOffset)
		{
			if (stripOnLeft == null || stripOnRight == null)
			{
				return;
			}
			int num = Math.Max(stripOnLeft.Length, stripOnRight.Length);
			int num2 = Math.Min(stripOnLeft.Length, stripOnRight.Length);
			for (int i = 0; i < leftStripStartOffset; i++)
			{
				this.PairLeftRight(stripOnLeft[i], stripOnRight[0]);
			}
			for (int j = 0; j < num2; j++)
			{
				this.PairLeftRight(stripOnLeft[j + leftStripStartOffset], stripOnRight[j]);
			}
			for (int k = num2; k < num; k++)
			{
				if (stripOnLeft.Length > k)
				{
					stripOnLeft[k].Right = stripOnRight[stripOnRight.Length - 1].ID;
				}
				if (stripOnRight.Length > k)
				{
					stripOnRight[k].Left = stripOnLeft[stripOnLeft.Length - 1].ID;
				}
			}
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x00624670 File Offset: 0x00622870
		public void LinkVerticalStripRightSideToSingle(UILinkPoint[] strip, UILinkPoint theSingle)
		{
			if (strip == null || theSingle == null)
			{
				return;
			}
			int num = Math.Max(strip.Length, 1);
			int num2 = Math.Min(strip.Length, 1);
			for (int i = 0; i < num2; i++)
			{
				this.PairLeftRight(strip[i], theSingle);
			}
			for (int j = num2; j < num; j++)
			{
				if (strip.Length > j)
				{
					strip[j].Right = theSingle.ID;
				}
			}
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x006246D0 File Offset: 0x006228D0
		public void RemovePointsOutOfView(List<SnapPoint> pts, UIElement containerPanel, SpriteBatch spriteBatch)
		{
			float scaleFactor = 1f / Main.UIScale;
			Rectangle clippingRectangle = containerPanel.GetClippingRectangle(spriteBatch);
			Vector2 minimum = clippingRectangle.TopLeft() * scaleFactor;
			Vector2 maximum = clippingRectangle.BottomRight() * scaleFactor;
			for (int i = 0; i < pts.Count; i++)
			{
				if (!pts[i].Position.Between(minimum, maximum))
				{
					pts.Remove(pts[i]);
					i--;
				}
			}
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x00624744 File Offset: 0x00622944
		public void LinkHorizontalStripBottomSideToSingle(UILinkPoint[] strip, UILinkPoint theSingle)
		{
			if (strip == null || theSingle == null)
			{
				return;
			}
			for (int i = strip.Length - 1; i >= 0; i--)
			{
				this.PairUpDown(strip[i], theSingle);
			}
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00624774 File Offset: 0x00622974
		public void LinkHorizontalStripUpSideToSingle(UILinkPoint[] strip, UILinkPoint theSingle)
		{
			if (strip == null || theSingle == null)
			{
				return;
			}
			for (int i = strip.Length - 1; i >= 0; i--)
			{
				this.PairUpDown(theSingle, strip[i]);
			}
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x006247A2 File Offset: 0x006229A2
		public void LinkVerticalStripBottomSideToSingle(UILinkPoint[] strip, UILinkPoint theSingle)
		{
			if (strip == null || theSingle == null)
			{
				return;
			}
			this.PairUpDown(strip[strip.Length - 1], theSingle);
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x006247BC File Offset: 0x006229BC
		public UILinkPoint[] CreateUILinkStripVertical(ref int currentID, List<SnapPoint> currentStrip)
		{
			UILinkPoint[] array = new UILinkPoint[currentStrip.Count];
			for (int i = 0; i < currentStrip.Count; i++)
			{
				UILinkPoint[] array2 = array;
				int num = i;
				int num2 = currentID;
				currentID = num2 + 1;
				array2[num] = this.MakeLinkPointFromSnapPoint(num2, currentStrip[i]);
			}
			for (int j = 0; j < currentStrip.Count - 1; j++)
			{
				this.PairUpDown(array[j], array[j + 1]);
			}
			return array;
		}

		// Token: 0x06003F44 RID: 16196 RVA: 0x00624824 File Offset: 0x00622A24
		public UILinkPoint[] CreateUILinkStripHorizontal(ref int currentID, List<SnapPoint> currentStrip)
		{
			UILinkPoint[] array = new UILinkPoint[currentStrip.Count];
			for (int i = 0; i < currentStrip.Count; i++)
			{
				UILinkPoint[] array2 = array;
				int num = i;
				int num2 = currentID;
				currentID = num2 + 1;
				array2[num] = this.MakeLinkPointFromSnapPoint(num2, currentStrip[i]);
			}
			for (int j = 0; j < currentStrip.Count - 1; j++)
			{
				this.PairLeftRight(array[j], array[j + 1]);
			}
			return array;
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x0062488C File Offset: 0x00622A8C
		public void TryMovingBackIntoCreativeGridIfOutOfIt(int start, int currentID)
		{
			List<UILinkPoint> list = new List<UILinkPoint>();
			for (int i = start; i < currentID; i++)
			{
				list.Add(UILinkPointNavigator.Points[i]);
			}
			if (PlayerInput.UsingGamepadUI && UILinkPointNavigator.CurrentPoint >= currentID)
			{
				this.MoveToVisuallyClosestPoint(list);
			}
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x006248D4 File Offset: 0x00622AD4
		public void MoveToVisuallyClosestPoint(List<UILinkPoint> lostrefpoints)
		{
			Dictionary<int, UILinkPoint> points = UILinkPointNavigator.Points;
			Vector2 mouseScreen = Main.MouseScreen;
			UILinkPoint uilinkPoint = null;
			foreach (UILinkPoint uilinkPoint2 in lostrefpoints)
			{
				if (uilinkPoint == null || Vector2.Distance(mouseScreen, uilinkPoint.Position) > Vector2.Distance(mouseScreen, uilinkPoint2.Position))
				{
					uilinkPoint = uilinkPoint2;
				}
			}
			if (uilinkPoint != null)
			{
				UILinkPointNavigator.ChangePoint(uilinkPoint.ID);
			}
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x00624958 File Offset: 0x00622B58
		public List<SnapPoint> GetOrderedPointsByCategoryName(List<SnapPoint> pts, string name)
		{
			return (from x in pts
			where x.Name == name
			orderby x.Id
			select x).ToList<SnapPoint>();
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x006249AD File Offset: 0x00622BAD
		public void PairLeftRight(UILinkPoint leftSide, UILinkPoint rightSide)
		{
			if (leftSide != null)
			{
				leftSide.Right = ((rightSide == null) ? -1 : rightSide.ID);
			}
			if (rightSide != null)
			{
				rightSide.Left = ((leftSide == null) ? -1 : leftSide.ID);
			}
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x006249D9 File Offset: 0x00622BD9
		public void PairUpDown(UILinkPoint upSide, UILinkPoint downSide)
		{
			if (upSide != null)
			{
				upSide.Down = ((downSide == null) ? -1 : downSide.ID);
			}
			if (downSide != null)
			{
				downSide.Up = ((upSide == null) ? -1 : upSide.ID);
			}
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x0062340D File Offset: 0x0062160D
		public UILinkPoint MakeLinkPointFromSnapPoint(int id, SnapPoint snap)
		{
			UILinkPointNavigator.SetPosition(id, snap.Position);
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[id];
			uilinkPoint.Unlink();
			return uilinkPoint;
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x00624A08 File Offset: 0x00622C08
		public UILinkPoint GetLinkPoint(int id, UIElement element)
		{
			SnapPoint snap;
			if (element.GetSnapPoint(out snap))
			{
				return this.MakeLinkPointFromSnapPoint(id, snap);
			}
			return null;
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x00624A2C File Offset: 0x00622C2C
		public UILinkPoint TryMakeLinkPoint(ref int id, SnapPoint snap)
		{
			if (snap == null)
			{
				return null;
			}
			int num = id;
			id = num + 1;
			return this.MakeLinkPointFromSnapPoint(num, snap);
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x00624A50 File Offset: 0x00622C50
		public UILinkPoint[] GetVerticalStripFromCategoryName(ref int currentID, List<SnapPoint> pts, string categoryName)
		{
			List<SnapPoint> orderedPointsByCategoryName = this.GetOrderedPointsByCategoryName(pts, categoryName);
			UILinkPoint[] result = null;
			if (orderedPointsByCategoryName.Count > 0)
			{
				result = this.CreateUILinkStripVertical(ref currentID, orderedPointsByCategoryName);
			}
			return result;
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x00624A7C File Offset: 0x00622C7C
		public void MoveToVisuallyClosestPoint(int idRangeStartInclusive, int idRangeEndExclusive)
		{
			if (UILinkPointNavigator.CurrentPoint >= idRangeStartInclusive && UILinkPointNavigator.CurrentPoint < idRangeEndExclusive)
			{
				return;
			}
			Dictionary<int, UILinkPoint> points = UILinkPointNavigator.Points;
			Vector2 mouseScreen = Main.MouseScreen;
			UILinkPoint uilinkPoint = null;
			for (int i = idRangeStartInclusive; i < idRangeEndExclusive; i++)
			{
				UILinkPoint uilinkPoint2;
				if (!points.TryGetValue(i, out uilinkPoint2))
				{
					return;
				}
				if (uilinkPoint == null || Vector2.Distance(mouseScreen, uilinkPoint.Position) > Vector2.Distance(mouseScreen, uilinkPoint2.Position))
				{
					uilinkPoint = uilinkPoint2;
				}
			}
			if (uilinkPoint != null)
			{
				UILinkPointNavigator.ChangePoint(uilinkPoint.ID);
			}
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x00624AF0 File Offset: 0x00622CF0
		public void CullPointsOutOfElementArea(SpriteBatch spriteBatch, List<SnapPoint> pointsAtMiddle, UIElement container)
		{
			float scaleFactor = 1f / Main.UIScale;
			Rectangle clippingRectangle = container.GetClippingRectangle(spriteBatch);
			Vector2 minimum = clippingRectangle.TopLeft() * scaleFactor;
			Vector2 maximum = clippingRectangle.BottomRight() * scaleFactor;
			for (int i = 0; i < pointsAtMiddle.Count; i++)
			{
				if (!pointsAtMiddle[i].Position.Between(minimum, maximum))
				{
					pointsAtMiddle.Remove(pointsAtMiddle[i]);
					i--;
				}
			}
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x00624B64 File Offset: 0x00622D64
		public void KeepCurrentPointInRangeAfterGridScroll(UILinkPoint[,] grid)
		{
			int length = grid.GetLength(0);
			int length2 = grid.GetLength(1);
			if (length == 0 || length2 == 0 || grid[0, 0] == null)
			{
				return;
			}
			int id = grid[0, 0].ID;
			int num = UILinkPointNavigator.CurrentPoint - id;
			if (num < 0 || num >= length * (length2 + 1))
			{
				return;
			}
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[UILinkPointNavigator.CurrentPoint];
			int page = uilinkPoint.Page;
			UILinkPoint uilinkPoint2 = (num < length * length2) ? grid[num % length, num / length] : null;
			if (uilinkPoint2 != null)
			{
				Invariant.Assert(uilinkPoint2 == uilinkPoint, "Grid point mismatch");
				return;
			}
			Invariant.Assert(uilinkPoint.Page == grid[0, 0].Page, "Page mismatch");
			if (uilinkPoint.Page != grid[0, 0].Page)
			{
				return;
			}
			if (uilinkPoint.Up < 0 && uilinkPoint.Up >= id && uilinkPoint.Up < UILinkPointNavigator.CurrentPoint)
			{
				return;
			}
			UILinkPoint uilinkPoint3 = UILinkPointNavigator.Points[uilinkPoint.Up];
			Invariant.Assert(uilinkPoint.Page == uilinkPoint3.Page, "Page mismatch 2");
			UILinkPointNavigator.ChangePoint(uilinkPoint3.ID);
		}
	}
}
