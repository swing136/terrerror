using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.GameContent.UI.Elements;

namespace Terraria.UI
{
	// Token: 0x0200023A RID: 570
	public class UIElement : IComparable
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x0051EEB6 File Offset: 0x0051D0B6
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x0051EEBE File Offset: 0x0051D0BE
		public UIElement Parent { get; private set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x0051EEC7 File Offset: 0x0051D0C7
		// (set) Token: 0x06001E2F RID: 7727 RVA: 0x0051EECF File Offset: 0x0051D0CF
		public int UniqueId { get; private set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x0051EED8 File Offset: 0x0051D0D8
		public IEnumerable<UIElement> Children
		{
			get
			{
				return this.Elements;
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001E31 RID: 7729 RVA: 0x0051EEE0 File Offset: 0x0051D0E0
		// (remove) Token: 0x06001E32 RID: 7730 RVA: 0x0051EF18 File Offset: 0x0051D118
		public event UIElement.MouseEvent OnLeftMouseDown;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06001E33 RID: 7731 RVA: 0x0051EF50 File Offset: 0x0051D150
		// (remove) Token: 0x06001E34 RID: 7732 RVA: 0x0051EF88 File Offset: 0x0051D188
		public event UIElement.MouseEvent OnLeftMouseUp;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06001E35 RID: 7733 RVA: 0x0051EFC0 File Offset: 0x0051D1C0
		// (remove) Token: 0x06001E36 RID: 7734 RVA: 0x0051EFF8 File Offset: 0x0051D1F8
		public event UIElement.MouseEvent OnLeftClick;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06001E37 RID: 7735 RVA: 0x0051F030 File Offset: 0x0051D230
		// (remove) Token: 0x06001E38 RID: 7736 RVA: 0x0051F068 File Offset: 0x0051D268
		public event UIElement.MouseEvent OnLeftDoubleClick;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001E39 RID: 7737 RVA: 0x0051F0A0 File Offset: 0x0051D2A0
		// (remove) Token: 0x06001E3A RID: 7738 RVA: 0x0051F0D8 File Offset: 0x0051D2D8
		public event UIElement.MouseEvent OnRightMouseDown;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001E3B RID: 7739 RVA: 0x0051F110 File Offset: 0x0051D310
		// (remove) Token: 0x06001E3C RID: 7740 RVA: 0x0051F148 File Offset: 0x0051D348
		public event UIElement.MouseEvent OnRightMouseUp;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06001E3D RID: 7741 RVA: 0x0051F180 File Offset: 0x0051D380
		// (remove) Token: 0x06001E3E RID: 7742 RVA: 0x0051F1B8 File Offset: 0x0051D3B8
		public event UIElement.MouseEvent OnRightClick;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001E3F RID: 7743 RVA: 0x0051F1F0 File Offset: 0x0051D3F0
		// (remove) Token: 0x06001E40 RID: 7744 RVA: 0x0051F228 File Offset: 0x0051D428
		public event UIElement.MouseEvent OnRightDoubleClick;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06001E41 RID: 7745 RVA: 0x0051F260 File Offset: 0x0051D460
		// (remove) Token: 0x06001E42 RID: 7746 RVA: 0x0051F298 File Offset: 0x0051D498
		public event UIElement.MouseEvent OnMouseOver;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06001E43 RID: 7747 RVA: 0x0051F2D0 File Offset: 0x0051D4D0
		// (remove) Token: 0x06001E44 RID: 7748 RVA: 0x0051F308 File Offset: 0x0051D508
		public event UIElement.MouseEvent OnMouseOut;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06001E45 RID: 7749 RVA: 0x0051F340 File Offset: 0x0051D540
		// (remove) Token: 0x06001E46 RID: 7750 RVA: 0x0051F378 File Offset: 0x0051D578
		public event UIElement.ScrollWheelEvent OnScrollWheel;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06001E47 RID: 7751 RVA: 0x0051F3B0 File Offset: 0x0051D5B0
		// (remove) Token: 0x06001E48 RID: 7752 RVA: 0x0051F3E8 File Offset: 0x0051D5E8
		public event UIElement.ElementEvent OnUpdate;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001E49 RID: 7753 RVA: 0x0051F420 File Offset: 0x0051D620
		// (remove) Token: 0x06001E4A RID: 7754 RVA: 0x0051F458 File Offset: 0x0051D658
		public event UIElement.DrawEvent OnDraw;

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x0051F48D File Offset: 0x0051D68D
		// (set) Token: 0x06001E4C RID: 7756 RVA: 0x0051F495 File Offset: 0x0051D695
		public bool IsMouseHovering { get; private set; }

		// Token: 0x06001E4D RID: 7757 RVA: 0x0051F4A0 File Offset: 0x0051D6A0
		public UIElement()
		{
			this.UniqueId = UIElement._idCounter++;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0051F500 File Offset: 0x0051D700
		public void SetSnapPoint(string name, int id, Vector2? anchor = null, Vector2? offset = null)
		{
			if (anchor == null)
			{
				anchor = new Vector2?(new Vector2(0.5f));
			}
			if (offset == null)
			{
				offset = new Vector2?(Vector2.Zero);
			}
			this._snapPoint = new SnapPoint(name, id, anchor.Value, offset.Value);
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x0051F557 File Offset: 0x0051D757
		public bool GetSnapPoint(out SnapPoint point)
		{
			point = this._snapPoint;
			if (this._snapPoint != null)
			{
				this._snapPoint.Calculate(this);
			}
			return this._snapPoint != null;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0051F580 File Offset: 0x0051D780
		public virtual void ExecuteRecursively(UIElement.UIElementAction action)
		{
			action(this);
			foreach (UIElement uielement in this.Elements)
			{
				uielement.ExecuteRecursively(action);
			}
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void DrawSelf(SpriteBatch spriteBatch)
		{
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0051F5D8 File Offset: 0x0051D7D8
		protected virtual void DrawChildren(SpriteBatch spriteBatch)
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Draw(spriteBatch);
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0051F62C File Offset: 0x0051D82C
		public void Append(UIElement element)
		{
			element.Remove();
			element.Parent = this;
			this.Elements.Add(element);
			element.Recalculate();
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0051F64D File Offset: 0x0051D84D
		public void Remove()
		{
			if (this.Parent != null)
			{
				this.Parent.RemoveChild(this);
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0051F663 File Offset: 0x0051D863
		public void RemoveChild(UIElement child)
		{
			this.Elements.Remove(child);
			child.Parent = null;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0051F67C File Offset: 0x0051D87C
		public void RemoveAllChildren()
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Parent = null;
			}
			this.Elements.Clear();
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x0051F6D8 File Offset: 0x0051D8D8
		public virtual void Draw(SpriteBatch spriteBatch)
		{
			if (this.OnDraw != null)
			{
				this.OnDraw(this, spriteBatch);
			}
			bool overflowHidden = this.OverflowHidden;
			bool useImmediateMode = this.UseImmediateMode;
			RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
			Rectangle scissorRectangle = spriteBatch.GraphicsDevice.ScissorRectangle;
			SamplerState anisotropicClamp = SamplerState.AnisotropicClamp;
			if (useImmediateMode || this.OverrideSamplerState != null)
			{
				spriteBatch.End();
				spriteBatch.Begin(useImmediateMode ? SpriteSortMode.Immediate : SpriteSortMode.Deferred, BlendState.AlphaBlend, (this.OverrideSamplerState != null) ? this.OverrideSamplerState : anisotropicClamp, DepthStencilState.None, UIElement.OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
				this.DrawSelf(spriteBatch);
				spriteBatch.End();
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, UIElement.OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
			}
			else
			{
				this.DrawSelf(spriteBatch);
			}
			if (overflowHidden)
			{
				spriteBatch.End();
				Rectangle clippingRectangle = this.GetClippingRectangle(spriteBatch);
				spriteBatch.GraphicsDevice.ScissorRectangle = clippingRectangle;
				spriteBatch.GraphicsDevice.RasterizerState = UIElement.OverflowHiddenRasterizerState;
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, UIElement.OverflowHiddenRasterizerState, null, Main.UIScaleMatrix);
			}
			this.DrawChildren(spriteBatch);
			if (overflowHidden)
			{
				spriteBatch.End();
				spriteBatch.GraphicsDevice.ScissorRectangle = scissorRectangle;
				spriteBatch.GraphicsDevice.RasterizerState = rasterizerState;
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);
			}
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0051F828 File Offset: 0x0051DA28
		public virtual void Update(GameTime gameTime)
		{
			if (this.OnUpdate != null)
			{
				this.OnUpdate(this);
			}
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Update(gameTime);
			}
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x0051F890 File Offset: 0x0051DA90
		public Rectangle GetClippingRectangle(SpriteBatch spriteBatch)
		{
			Vector2 vector = new Vector2(this._innerDimensions.X, this._innerDimensions.Y);
			Vector2 vector2 = new Vector2(this._innerDimensions.Width, this._innerDimensions.Height) + vector;
			vector = Vector2.Transform(vector, Main.UIScaleMatrix);
			vector2 = Vector2.Transform(vector2, Main.UIScaleMatrix);
			Rectangle rectangle = new Rectangle((int)vector.X, (int)vector.Y, (int)(vector2.X - vector.X), (int)(vector2.Y - vector.Y));
			int num = (int)((float)Main.screenWidth * Main.UIScale);
			int num2 = (int)((float)Main.screenHeight * Main.UIScale);
			rectangle.X = Utils.Clamp<int>(rectangle.X, 0, num);
			rectangle.Y = Utils.Clamp<int>(rectangle.Y, 0, num2);
			rectangle.Width = Utils.Clamp<int>(rectangle.Width, 0, num - rectangle.X);
			rectangle.Height = Utils.Clamp<int>(rectangle.Height, 0, num2 - rectangle.Y);
			Rectangle scissorRectangle = spriteBatch.GraphicsDevice.ScissorRectangle;
			int num3 = Utils.Clamp<int>(rectangle.Left, scissorRectangle.Left, scissorRectangle.Right);
			int num4 = Utils.Clamp<int>(rectangle.Top, scissorRectangle.Top, scissorRectangle.Bottom);
			int num5 = Utils.Clamp<int>(rectangle.Right, scissorRectangle.Left, scissorRectangle.Right);
			int num6 = Utils.Clamp<int>(rectangle.Bottom, scissorRectangle.Top, scissorRectangle.Bottom);
			return new Rectangle(num3, num4, num5 - num3, num6 - num4);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x0051FA34 File Offset: 0x0051DC34
		public virtual List<SnapPoint> GetSnapPoints()
		{
			List<SnapPoint> list = new List<SnapPoint>();
			SnapPoint item;
			if (this.GetSnapPoint(out item))
			{
				list.Add(item);
			}
			foreach (UIElement uielement in this.Elements)
			{
				list.AddRange(uielement.GetSnapPoints());
			}
			return list;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0051FAA4 File Offset: 0x0051DCA4
		public virtual void Recalculate()
		{
			CalculatedStyle parentDimensions;
			if (this.Parent != null)
			{
				parentDimensions = this.Parent.GetInnerDimensions();
			}
			else
			{
				parentDimensions = UserInterface.ActiveInstance.GetDimensions();
			}
			if (this.Parent != null && this.Parent is UIList)
			{
				parentDimensions.Height = float.MaxValue;
			}
			CalculatedStyle dimensionsBasedOnParentDimensions = this.GetDimensionsBasedOnParentDimensions(parentDimensions);
			this._outerDimensions = dimensionsBasedOnParentDimensions;
			dimensionsBasedOnParentDimensions.X += this.MarginLeft;
			dimensionsBasedOnParentDimensions.Y += this.MarginTop;
			dimensionsBasedOnParentDimensions.Width -= this.MarginLeft + this.MarginRight;
			dimensionsBasedOnParentDimensions.Height -= this.MarginTop + this.MarginBottom;
			this._dimensions = dimensionsBasedOnParentDimensions;
			dimensionsBasedOnParentDimensions.X += this.PaddingLeft;
			dimensionsBasedOnParentDimensions.Y += this.PaddingTop;
			dimensionsBasedOnParentDimensions.Width -= this.PaddingLeft + this.PaddingRight;
			dimensionsBasedOnParentDimensions.Height -= this.PaddingTop + this.PaddingBottom;
			this._innerDimensions = dimensionsBasedOnParentDimensions;
			this.RecalculateChildren();
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0051FBBC File Offset: 0x0051DDBC
		private CalculatedStyle GetDimensionsBasedOnParentDimensions(CalculatedStyle parentDimensions)
		{
			CalculatedStyle calculatedStyle;
			calculatedStyle.X = this.Left.GetValue(parentDimensions.Width) + parentDimensions.X;
			calculatedStyle.Y = this.Top.GetValue(parentDimensions.Height) + parentDimensions.Y;
			float value = this.MinWidth.GetValue(parentDimensions.Width);
			float value2 = this.MaxWidth.GetValue(parentDimensions.Width);
			float value3 = this.MinHeight.GetValue(parentDimensions.Height);
			float value4 = this.MaxHeight.GetValue(parentDimensions.Height);
			calculatedStyle.Width = MathHelper.Clamp(this.Width.GetValue(parentDimensions.Width), value, value2);
			calculatedStyle.Height = MathHelper.Clamp(this.Height.GetValue(parentDimensions.Height), value3, value4);
			calculatedStyle.Width += this.MarginLeft + this.MarginRight;
			calculatedStyle.Height += this.MarginTop + this.MarginBottom;
			calculatedStyle.X += parentDimensions.Width * this.HAlign - calculatedStyle.Width * this.HAlign;
			calculatedStyle.Y += parentDimensions.Height * this.VAlign - calculatedStyle.Height * this.VAlign;
			return calculatedStyle;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x0051FD0C File Offset: 0x0051DF0C
		public UIElement GetElementAt(Vector2 point)
		{
			UIElement uielement = null;
			for (int i = this.Elements.Count - 1; i >= 0; i--)
			{
				UIElement uielement2 = this.Elements[i];
				if (!uielement2.IgnoresMouseInteraction && uielement2.ContainsPoint(point))
				{
					uielement = uielement2;
					if (!uielement2.PassThroughMouseInteraction)
					{
						break;
					}
				}
			}
			if (uielement != null)
			{
				return uielement.GetElementAt(point);
			}
			if (this.IgnoresMouseInteraction)
			{
				return null;
			}
			if (this.ContainsPoint(point))
			{
				return this;
			}
			return null;
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0051FD7C File Offset: 0x0051DF7C
		public virtual bool ContainsPoint(Vector2 point)
		{
			return this._dimensions.ToRectangle().Contains(point.ToPoint());
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0051FDA2 File Offset: 0x0051DFA2
		public virtual Rectangle GetViewCullingArea()
		{
			return this._dimensions.ToRectangle();
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0051FDAF File Offset: 0x0051DFAF
		public void SetPadding(float pixels)
		{
			this.PaddingBottom = pixels;
			this.PaddingLeft = pixels;
			this.PaddingRight = pixels;
			this.PaddingTop = pixels;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0051FDD0 File Offset: 0x0051DFD0
		public virtual void RecalculateChildren()
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Recalculate();
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0051FE20 File Offset: 0x0051E020
		public CalculatedStyle GetInnerDimensions()
		{
			return this._innerDimensions;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0051FE28 File Offset: 0x0051E028
		public CalculatedStyle GetDimensions()
		{
			return this._dimensions;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0051FE30 File Offset: 0x0051E030
		public CalculatedStyle GetOuterDimensions()
		{
			return this._outerDimensions;
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0051FE38 File Offset: 0x0051E038
		public void CopyStyle(UIElement element)
		{
			this.Top = element.Top;
			this.Left = element.Left;
			this.Width = element.Width;
			this.Height = element.Height;
			this.PaddingBottom = element.PaddingBottom;
			this.PaddingLeft = element.PaddingLeft;
			this.PaddingRight = element.PaddingRight;
			this.PaddingTop = element.PaddingTop;
			this.HAlign = element.HAlign;
			this.VAlign = element.VAlign;
			this.MinWidth = element.MinWidth;
			this.MaxWidth = element.MaxWidth;
			this.MinHeight = element.MinHeight;
			this.MaxHeight = element.MaxHeight;
			this.Recalculate();
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0051FEF3 File Offset: 0x0051E0F3
		public virtual void LeftMouseDown(UIMouseEvent evt)
		{
			if (this.OnLeftMouseDown != null)
			{
				this.OnLeftMouseDown(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.LeftMouseDown(evt);
			}
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0051FF1E File Offset: 0x0051E11E
		public virtual void LeftMouseUp(UIMouseEvent evt)
		{
			if (this.OnLeftMouseUp != null)
			{
				this.OnLeftMouseUp(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.LeftMouseUp(evt);
			}
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x0051FF49 File Offset: 0x0051E149
		public virtual void LeftClick(UIMouseEvent evt)
		{
			if (this.OnLeftClick != null)
			{
				this.OnLeftClick(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.LeftClick(evt);
			}
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0051FF74 File Offset: 0x0051E174
		public virtual void LeftDoubleClick(UIMouseEvent evt)
		{
			if (this.OnLeftDoubleClick != null)
			{
				this.OnLeftDoubleClick(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.LeftDoubleClick(evt);
			}
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0051FF9F File Offset: 0x0051E19F
		public virtual void RightMouseDown(UIMouseEvent evt)
		{
			if (this.OnRightMouseDown != null)
			{
				this.OnRightMouseDown(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.RightMouseDown(evt);
			}
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0051FFCA File Offset: 0x0051E1CA
		public virtual void RightMouseUp(UIMouseEvent evt)
		{
			if (this.OnRightMouseUp != null)
			{
				this.OnRightMouseUp(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.RightMouseUp(evt);
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x0051FFF5 File Offset: 0x0051E1F5
		public virtual void RightClick(UIMouseEvent evt)
		{
			if (this.OnRightClick != null)
			{
				this.OnRightClick(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.RightClick(evt);
			}
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x00520020 File Offset: 0x0051E220
		public virtual void RightDoubleClick(UIMouseEvent evt)
		{
			if (this.OnRightDoubleClick != null)
			{
				this.OnRightDoubleClick(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.RightDoubleClick(evt);
			}
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0052004B File Offset: 0x0051E24B
		public virtual void MouseOver(UIMouseEvent evt)
		{
			this.IsMouseHovering = true;
			if (this.OnMouseOver != null)
			{
				this.OnMouseOver(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.MouseOver(evt);
			}
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0052007D File Offset: 0x0051E27D
		public virtual void MouseOut(UIMouseEvent evt)
		{
			this.IsMouseHovering = false;
			if (this.OnMouseOut != null)
			{
				this.OnMouseOut(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.MouseOut(evt);
			}
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x005200AF File Offset: 0x0051E2AF
		public virtual void ScrollWheel(UIScrollWheelEvent evt)
		{
			if (this.OnScrollWheel != null)
			{
				this.OnScrollWheel(evt, this);
			}
			if (this.Parent != null)
			{
				this.Parent.ScrollWheel(evt);
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x005200DC File Offset: 0x0051E2DC
		public void Activate()
		{
			if (!this._isInitialized)
			{
				this.Initialize();
			}
			this.OnActivate();
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Activate();
			}
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnActivate()
		{
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x00520140 File Offset: 0x0051E340
		[Conditional("DEBUG")]
		public void DrawDebugHitbox(BasicDebugDrawer drawer, float colorIntensity = 0f)
		{
			if (this.IsMouseHovering)
			{
				colorIntensity += 0.1f;
			}
			Color color = Main.hslToRgb(colorIntensity, colorIntensity, 0.5f, byte.MaxValue);
			CalculatedStyle innerDimensions = this.GetInnerDimensions();
			drawer.DrawLine(innerDimensions.Position(), innerDimensions.Position() + new Vector2(innerDimensions.Width, 0f), 2f, color);
			drawer.DrawLine(innerDimensions.Position() + new Vector2(innerDimensions.Width, 0f), innerDimensions.Position() + new Vector2(innerDimensions.Width, innerDimensions.Height), 2f, color);
			drawer.DrawLine(innerDimensions.Position() + new Vector2(innerDimensions.Width, innerDimensions.Height), innerDimensions.Position() + new Vector2(0f, innerDimensions.Height), 2f, color);
			drawer.DrawLine(innerDimensions.Position() + new Vector2(0f, innerDimensions.Height), innerDimensions.Position(), 2f, color);
			foreach (UIElement uielement in this.Elements)
			{
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x005202A0 File Offset: 0x0051E4A0
		public void Deactivate()
		{
			this.OnDeactivate();
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Deactivate();
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnDeactivate()
		{
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x005202F8 File Offset: 0x0051E4F8
		public void Initialize()
		{
			this.OnInitialize();
			this._isInitialized = true;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnInitialize()
		{
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public virtual int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x04001897 RID: 6295
		protected readonly List<UIElement> Elements = new List<UIElement>();

		// Token: 0x04001899 RID: 6297
		public StyleDimension Top;

		// Token: 0x0400189A RID: 6298
		public StyleDimension Left;

		// Token: 0x0400189B RID: 6299
		public StyleDimension Width;

		// Token: 0x0400189C RID: 6300
		public StyleDimension Height;

		// Token: 0x0400189D RID: 6301
		public StyleDimension MaxWidth = StyleDimension.Fill;

		// Token: 0x0400189E RID: 6302
		public StyleDimension MaxHeight = StyleDimension.Fill;

		// Token: 0x0400189F RID: 6303
		public StyleDimension MinWidth = StyleDimension.Empty;

		// Token: 0x040018A0 RID: 6304
		public StyleDimension MinHeight = StyleDimension.Empty;

		// Token: 0x040018AE RID: 6318
		private bool _isInitialized;

		// Token: 0x040018AF RID: 6319
		public bool IgnoresMouseInteraction;

		// Token: 0x040018B0 RID: 6320
		public bool PassThroughMouseInteraction;

		// Token: 0x040018B1 RID: 6321
		public bool OverflowHidden;

		// Token: 0x040018B2 RID: 6322
		public SamplerState OverrideSamplerState;

		// Token: 0x040018B3 RID: 6323
		public float PaddingTop;

		// Token: 0x040018B4 RID: 6324
		public float PaddingLeft;

		// Token: 0x040018B5 RID: 6325
		public float PaddingRight;

		// Token: 0x040018B6 RID: 6326
		public float PaddingBottom;

		// Token: 0x040018B7 RID: 6327
		public float MarginTop;

		// Token: 0x040018B8 RID: 6328
		public float MarginLeft;

		// Token: 0x040018B9 RID: 6329
		public float MarginRight;

		// Token: 0x040018BA RID: 6330
		public float MarginBottom;

		// Token: 0x040018BB RID: 6331
		public float HAlign;

		// Token: 0x040018BC RID: 6332
		public float VAlign;

		// Token: 0x040018BD RID: 6333
		private CalculatedStyle _innerDimensions;

		// Token: 0x040018BE RID: 6334
		private CalculatedStyle _dimensions;

		// Token: 0x040018BF RID: 6335
		private CalculatedStyle _outerDimensions;

		// Token: 0x040018C0 RID: 6336
		private static readonly RasterizerState OverflowHiddenRasterizerState = new RasterizerState
		{
			CullMode = CullMode.None,
			ScissorTestEnable = true
		};

		// Token: 0x040018C1 RID: 6337
		public bool UseImmediateMode;

		// Token: 0x040018C2 RID: 6338
		private SnapPoint _snapPoint;

		// Token: 0x040018C4 RID: 6340
		private static int _idCounter = 0;

		// Token: 0x0200023B RID: 571
		// (Invoke) Token: 0x06001E7B RID: 7803
		public delegate void MouseEvent(UIMouseEvent evt, UIElement listeningElement);

		// Token: 0x0200023C RID: 572
		// (Invoke) Token: 0x06001E7F RID: 7807
		public delegate void ScrollWheelEvent(UIScrollWheelEvent evt, UIElement listeningElement);

		// Token: 0x0200023D RID: 573
		// (Invoke) Token: 0x06001E83 RID: 7811
		public delegate void ElementEvent(UIElement affectedElement);

		// Token: 0x0200023E RID: 574
		// (Invoke) Token: 0x06001E87 RID: 7815
		public delegate void DrawEvent(UIElement affectedElement, SpriteBatch sb);

		// Token: 0x0200023F RID: 575
		// (Invoke) Token: 0x06001E8B RID: 7819
		public delegate void UIElementAction(UIElement element);
	}
}
