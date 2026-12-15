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
	// Token: 0x020005E8 RID: 1512
	public struct UIGamepadHelper
	{
		// Token: 0x060034C1 RID: 13505 RVA: 0x005E1960 File Offset: 0x005DFB60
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

		// Token: 0x060034C2 RID: 13506 RVA: 0x005E1AC0 File Offset: 0x005DFCC0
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

		// Token: 0x060034C3 RID: 13507 RVA: 0x005E1B68 File Offset: 0x005DFD68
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

		// Token: 0x060034C4 RID: 13508 RVA: 0x005E1BC8 File Offset: 0x005DFDC8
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

		// Token: 0x060034C5 RID: 13509 RVA: 0x005E1C3C File Offset: 0x005DFE3C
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

		// Token: 0x060034C6 RID: 13510 RVA: 0x005E1C6C File Offset: 0x005DFE6C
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

		// Token: 0x060034C7 RID: 13511 RVA: 0x005E1C9A File Offset: 0x005DFE9A
		public void LinkVerticalStripBottomSideToSingle(UILinkPoint[] strip, UILinkPoint theSingle)
		{
			if (strip == null || theSingle == null)
			{
				return;
			}
			this.PairUpDown(strip[strip.Length - 1], theSingle);
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x005E1CB4 File Offset: 0x005DFEB4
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

		// Token: 0x060034C9 RID: 13513 RVA: 0x005E1D1C File Offset: 0x005DFF1C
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

		// Token: 0x060034CA RID: 13514 RVA: 0x005E1D84 File Offset: 0x005DFF84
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

		// Token: 0x060034CB RID: 13515 RVA: 0x005E1DCC File Offset: 0x005DFFCC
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

		// Token: 0x060034CC RID: 13516 RVA: 0x005E1E50 File Offset: 0x005E0050
		public List<SnapPoint> GetOrderedPointsByCategoryName(List<SnapPoint> pts, string name)
		{
			return (from x in pts
			where x.Name == name
			orderby x.Id
			select x).ToList<SnapPoint>();
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x005E1EA5 File Offset: 0x005E00A5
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

		// Token: 0x060034CE RID: 13518 RVA: 0x005E1ED1 File Offset: 0x005E00D1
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

		// Token: 0x060034CF RID: 13519 RVA: 0x005E0905 File Offset: 0x005DEB05
		public UILinkPoint MakeLinkPointFromSnapPoint(int id, SnapPoint snap)
		{
			UILinkPointNavigator.SetPosition(id, snap.Position);
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[id];
			uilinkPoint.Unlink();
			return uilinkPoint;
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x005E1F00 File Offset: 0x005E0100
		public UILinkPoint GetLinkPoint(int id, UIElement element)
		{
			SnapPoint snap;
			if (element.GetSnapPoint(out snap))
			{
				return this.MakeLinkPointFromSnapPoint(id, snap);
			}
			return null;
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x005E1F24 File Offset: 0x005E0124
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

		// Token: 0x060034D2 RID: 13522 RVA: 0x005E1F48 File Offset: 0x005E0148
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

		// Token: 0x060034D3 RID: 13523 RVA: 0x005E1F74 File Offset: 0x005E0174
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

		// Token: 0x060034D4 RID: 13524 RVA: 0x005E1FE8 File Offset: 0x005E01E8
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

		// Token: 0x060034D5 RID: 13525 RVA: 0x005E205C File Offset: 0x005E025C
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
