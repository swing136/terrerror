using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.GameContent.UI.Elements;

namespace Terraria.UI
{
	// Token: 0x0200028D RID: 653
	public class UIElement : IComparable
	{
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x005465F7 File Offset: 0x005447F7
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x005465FF File Offset: 0x005447FF
		public UIElement Parent { get; private set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x00546608 File Offset: 0x00544808
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x00546610 File Offset: 0x00544810
		public int UniqueId { get; private set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x00546619 File Offset: 0x00544819
		public IEnumerable<UIElement> Children
		{
			get
			{
				return this.Elements;
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060021E5 RID: 8677 RVA: 0x00546624 File Offset: 0x00544824
		// (remove) Token: 0x060021E6 RID: 8678 RVA: 0x0054665C File Offset: 0x0054485C
		public event UIElement.MouseEvent OnLeftMouseDown;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060021E7 RID: 8679 RVA: 0x00546694 File Offset: 0x00544894
		// (remove) Token: 0x060021E8 RID: 8680 RVA: 0x005466CC File Offset: 0x005448CC
		public event UIElement.MouseEvent OnLeftMouseUp;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060021E9 RID: 8681 RVA: 0x00546704 File Offset: 0x00544904
		// (remove) Token: 0x060021EA RID: 8682 RVA: 0x0054673C File Offset: 0x0054493C
		public event UIElement.MouseEvent OnLeftClick;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060021EB RID: 8683 RVA: 0x00546774 File Offset: 0x00544974
		// (remove) Token: 0x060021EC RID: 8684 RVA: 0x005467AC File Offset: 0x005449AC
		public event UIElement.MouseEvent OnLeftDoubleClick;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060021ED RID: 8685 RVA: 0x005467E4 File Offset: 0x005449E4
		// (remove) Token: 0x060021EE RID: 8686 RVA: 0x0054681C File Offset: 0x00544A1C
		public event UIElement.MouseEvent OnRightMouseDown;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060021EF RID: 8687 RVA: 0x00546854 File Offset: 0x00544A54
		// (remove) Token: 0x060021F0 RID: 8688 RVA: 0x0054688C File Offset: 0x00544A8C
		public event UIElement.MouseEvent OnRightMouseUp;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060021F1 RID: 8689 RVA: 0x005468C4 File Offset: 0x00544AC4
		// (remove) Token: 0x060021F2 RID: 8690 RVA: 0x005468FC File Offset: 0x00544AFC
		public event UIElement.MouseEvent OnRightClick;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060021F3 RID: 8691 RVA: 0x00546934 File Offset: 0x00544B34
		// (remove) Token: 0x060021F4 RID: 8692 RVA: 0x0054696C File Offset: 0x00544B6C
		public event UIElement.MouseEvent OnRightDoubleClick;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060021F5 RID: 8693 RVA: 0x005469A4 File Offset: 0x00544BA4
		// (remove) Token: 0x060021F6 RID: 8694 RVA: 0x005469DC File Offset: 0x00544BDC
		public event UIElement.MouseEvent OnMouseOver;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060021F7 RID: 8695 RVA: 0x00546A14 File Offset: 0x00544C14
		// (remove) Token: 0x060021F8 RID: 8696 RVA: 0x00546A4C File Offset: 0x00544C4C
		public event UIElement.MouseEvent OnMouseOut;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060021F9 RID: 8697 RVA: 0x00546A84 File Offset: 0x00544C84
		// (remove) Token: 0x060021FA RID: 8698 RVA: 0x00546ABC File Offset: 0x00544CBC
		public event UIElement.ScrollWheelEvent OnScrollWheel;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060021FB RID: 8699 RVA: 0x00546AF4 File Offset: 0x00544CF4
		// (remove) Token: 0x060021FC RID: 8700 RVA: 0x00546B2C File Offset: 0x00544D2C
		public event UIElement.ElementEvent OnUpdate;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060021FD RID: 8701 RVA: 0x00546B64 File Offset: 0x00544D64
		// (remove) Token: 0x060021FE RID: 8702 RVA: 0x00546B9C File Offset: 0x00544D9C
		public event UIElement.DrawEvent OnDraw;

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060021FF RID: 8703 RVA: 0x00546BD1 File Offset: 0x00544DD1
		// (set) Token: 0x06002200 RID: 8704 RVA: 0x00546BD9 File Offset: 0x00544DD9
		public bool IsMouseHovering { get; private set; }

		// Token: 0x06002201 RID: 8705 RVA: 0x00546BE4 File Offset: 0x00544DE4
		public UIElement()
		{
			this.UniqueId = UIElement._idCounter++;
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x00546C44 File Offset: 0x00544E44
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

		// Token: 0x06002203 RID: 8707 RVA: 0x00546C9B File Offset: 0x00544E9B
		public bool GetSnapPoint(out SnapPoint point)
		{
			point = this._snapPoint;
			if (this._snapPoint != null)
			{
				this._snapPoint.Calculate(this);
			}
			return this._snapPoint != null;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00546CC4 File Offset: 0x00544EC4
		public virtual void ExecuteRecursively(UIElement.UIElementAction action)
		{
			action(this);
			foreach (UIElement uielement in this.Elements)
			{
				uielement.ExecuteRecursively(action);
			}
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void DrawSelf(SpriteBatch spriteBatch)
		{
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x00546D1C File Offset: 0x00544F1C
		protected virtual void DrawChildren(SpriteBatch spriteBatch)
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Draw(spriteBatch);
			}
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x00546D70 File Offset: 0x00544F70
		public void Append(UIElement element)
		{
			element.Remove();
			element.Parent = this;
			this.Elements.Add(element);
			element.Recalculate();
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x00546D91 File Offset: 0x00544F91
		public void Remove()
		{
			if (this.Parent != null)
			{
				this.Parent.RemoveChild(this);
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x00546DA7 File Offset: 0x00544FA7
		public void RemoveChild(UIElement child)
		{
			this.Elements.Remove(child);
			child.Parent = null;
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x00546DC0 File Offset: 0x00544FC0
		public void RemoveAllChildren()
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Parent = null;
			}
			this.Elements.Clear();
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x00546E1C File Offset: 0x0054501C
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

		// Token: 0x0600220C RID: 8716 RVA: 0x00546F6C File Offset: 0x0054516C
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

		// Token: 0x0600220D RID: 8717 RVA: 0x00546FD4 File Offset: 0x005451D4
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

		// Token: 0x0600220E RID: 8718 RVA: 0x00547178 File Offset: 0x00545378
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

		// Token: 0x0600220F RID: 8719 RVA: 0x005471E8 File Offset: 0x005453E8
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

		// Token: 0x06002210 RID: 8720 RVA: 0x00547300 File Offset: 0x00545500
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

		// Token: 0x06002211 RID: 8721 RVA: 0x00547450 File Offset: 0x00545650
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

		// Token: 0x06002212 RID: 8722 RVA: 0x005474C0 File Offset: 0x005456C0
		public virtual bool ContainsPoint(Vector2 point)
		{
			return this._dimensions.ToRectangle().Contains(point.ToPoint());
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x005474E6 File Offset: 0x005456E6
		public virtual Rectangle GetViewCullingArea()
		{
			return this._dimensions.ToRectangle();
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x005474F3 File Offset: 0x005456F3
		public void SetPadding(float pixels)
		{
			this.PaddingBottom = pixels;
			this.PaddingLeft = pixels;
			this.PaddingRight = pixels;
			this.PaddingTop = pixels;
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x00547514 File Offset: 0x00545714
		public virtual void RecalculateChildren()
		{
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Recalculate();
			}
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x00547564 File Offset: 0x00545764
		public CalculatedStyle GetInnerDimensions()
		{
			return this._innerDimensions;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x0054756C File Offset: 0x0054576C
		public CalculatedStyle GetDimensions()
		{
			return this._dimensions;
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x00547574 File Offset: 0x00545774
		public CalculatedStyle GetOuterDimensions()
		{
			return this._outerDimensions;
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x0054757C File Offset: 0x0054577C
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

		// Token: 0x0600221A RID: 8730 RVA: 0x00547637 File Offset: 0x00545837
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

		// Token: 0x0600221B RID: 8731 RVA: 0x00547662 File Offset: 0x00545862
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

		// Token: 0x0600221C RID: 8732 RVA: 0x0054768D File Offset: 0x0054588D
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

		// Token: 0x0600221D RID: 8733 RVA: 0x005476B8 File Offset: 0x005458B8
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

		// Token: 0x0600221E RID: 8734 RVA: 0x005476E3 File Offset: 0x005458E3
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

		// Token: 0x0600221F RID: 8735 RVA: 0x0054770E File Offset: 0x0054590E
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

		// Token: 0x06002220 RID: 8736 RVA: 0x00547739 File Offset: 0x00545939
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

		// Token: 0x06002221 RID: 8737 RVA: 0x00547764 File Offset: 0x00545964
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

		// Token: 0x06002222 RID: 8738 RVA: 0x0054778F File Offset: 0x0054598F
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

		// Token: 0x06002223 RID: 8739 RVA: 0x005477C1 File Offset: 0x005459C1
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

		// Token: 0x06002224 RID: 8740 RVA: 0x005477F3 File Offset: 0x005459F3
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

		// Token: 0x06002225 RID: 8741 RVA: 0x00547820 File Offset: 0x00545A20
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

		// Token: 0x06002226 RID: 8742 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnActivate()
		{
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x00547884 File Offset: 0x00545A84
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

		// Token: 0x06002228 RID: 8744 RVA: 0x005479E4 File Offset: 0x00545BE4
		public void Deactivate()
		{
			this.OnDeactivate();
			foreach (UIElement uielement in this.Elements)
			{
				uielement.Deactivate();
			}
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnDeactivate()
		{
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x00547A3C File Offset: 0x00545C3C
		public void Initialize()
		{
			this.OnInitialize();
			this._isInitialized = true;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnInitialize()
		{
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public virtual int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x04001B0A RID: 6922
		protected readonly List<UIElement> Elements = new List<UIElement>();

		// Token: 0x04001B0C RID: 6924
		public StyleDimension Top;

		// Token: 0x04001B0D RID: 6925
		public StyleDimension Left;

		// Token: 0x04001B0E RID: 6926
		public StyleDimension Width;

		// Token: 0x04001B0F RID: 6927
		public StyleDimension Height;

		// Token: 0x04001B10 RID: 6928
		public StyleDimension MaxWidth = StyleDimension.Fill;

		// Token: 0x04001B11 RID: 6929
		public StyleDimension MaxHeight = StyleDimension.Fill;

		// Token: 0x04001B12 RID: 6930
		public StyleDimension MinWidth = StyleDimension.Empty;

		// Token: 0x04001B13 RID: 6931
		public StyleDimension MinHeight = StyleDimension.Empty;

		// Token: 0x04001B21 RID: 6945
		private bool _isInitialized;

		// Token: 0x04001B22 RID: 6946
		public bool IgnoresMouseInteraction;

		// Token: 0x04001B23 RID: 6947
		public bool PassThroughMouseInteraction;

		// Token: 0x04001B24 RID: 6948
		public bool OverflowHidden;

		// Token: 0x04001B25 RID: 6949
		public SamplerState OverrideSamplerState;

		// Token: 0x04001B26 RID: 6950
		public float PaddingTop;

		// Token: 0x04001B27 RID: 6951
		public float PaddingLeft;

		// Token: 0x04001B28 RID: 6952
		public float PaddingRight;

		// Token: 0x04001B29 RID: 6953
		public float PaddingBottom;

		// Token: 0x04001B2A RID: 6954
		public float MarginTop;

		// Token: 0x04001B2B RID: 6955
		public float MarginLeft;

		// Token: 0x04001B2C RID: 6956
		public float MarginRight;

		// Token: 0x04001B2D RID: 6957
		public float MarginBottom;

		// Token: 0x04001B2E RID: 6958
		public float HAlign;

		// Token: 0x04001B2F RID: 6959
		public float VAlign;

		// Token: 0x04001B30 RID: 6960
		private CalculatedStyle _innerDimensions;

		// Token: 0x04001B31 RID: 6961
		private CalculatedStyle _dimensions;

		// Token: 0x04001B32 RID: 6962
		private CalculatedStyle _outerDimensions;

		// Token: 0x04001B33 RID: 6963
		private static readonly RasterizerState OverflowHiddenRasterizerState = new RasterizerState
		{
			CullMode = CullMode.None,
			ScissorTestEnable = true
		};

		// Token: 0x04001B34 RID: 6964
		public bool UseImmediateMode;

		// Token: 0x04001B35 RID: 6965
		private SnapPoint _snapPoint;

		// Token: 0x04001B37 RID: 6967
		private static int _idCounter = 0;

		// Token: 0x0200028E RID: 654
		// (Invoke) Token: 0x0600222F RID: 8751
		public delegate void MouseEvent(UIMouseEvent evt, UIElement listeningElement);

		// Token: 0x0200028F RID: 655
		// (Invoke) Token: 0x06002233 RID: 8755
		public delegate void ScrollWheelEvent(UIScrollWheelEvent evt, UIElement listeningElement);

		// Token: 0x02000290 RID: 656
		// (Invoke) Token: 0x06002237 RID: 8759
		public delegate void ElementEvent(UIElement affectedElement);

		// Token: 0x02000291 RID: 657
		// (Invoke) Token: 0x0600223B RID: 8763
		public delegate void DrawEvent(UIElement affectedElement, SpriteBatch sb);

		// Token: 0x02000292 RID: 658
		// (Invoke) Token: 0x0600223F RID: 8767
		public delegate void UIElementAction(UIElement element);
	}
}
