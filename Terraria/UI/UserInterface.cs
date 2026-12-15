using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.GameInput;
using Terraria.UI.Gamepad;

namespace Terraria.UI
{
	// Token: 0x02000298 RID: 664
	public class UserInterface
	{
		// Token: 0x06002248 RID: 8776 RVA: 0x00547AC9 File Offset: 0x00545CC9
		public void ClearPointers()
		{
			this.LeftMouse.Clear();
			this.RightMouse.Clear();
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x00547AE1 File Offset: 0x00545CE1
		public bool MouseCaptured()
		{
			return (this.LeftMouse.WasDown && this.LeftMouse.LastDown != null) || (this.RightMouse.WasDown && this.RightMouse.LastDown != null);
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x00547B1C File Offset: 0x00545D1C
		public void ResetLasts()
		{
			if (this._lastElementHover != null)
			{
				this._lastElementHover.MouseOut(new UIMouseEvent(this._lastElementHover, this.MousePosition));
			}
			this.ClearPointers();
			this._lastElementHover = null;
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x00547B4F File Offset: 0x00545D4F
		public void EscapeElements()
		{
			this.ResetLasts();
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x00547B57 File Offset: 0x00545D57
		public UIState CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x00547B60 File Offset: 0x00545D60
		public UserInterface()
		{
			UserInterface.InputPointerCache inputPointerCache = new UserInterface.InputPointerCache();
			inputPointerCache.MouseDownEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.LeftMouseDown(evt);
			};
			inputPointerCache.MouseUpEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.LeftMouseUp(evt);
			};
			inputPointerCache.ClickEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.LeftClick(evt);
			};
			inputPointerCache.DoubleClickEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.LeftDoubleClick(evt);
			};
			this.LeftMouse = inputPointerCache;
			UserInterface.InputPointerCache inputPointerCache2 = new UserInterface.InputPointerCache();
			inputPointerCache2.MouseDownEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.RightMouseDown(evt);
			};
			inputPointerCache2.MouseUpEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.RightMouseUp(evt);
			};
			inputPointerCache2.ClickEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.RightClick(evt);
			};
			inputPointerCache2.DoubleClickEvent = delegate(UIElement element, UIMouseEvent evt)
			{
				element.RightDoubleClick(evt);
			};
			this.RightMouse = inputPointerCache2;
			base..ctor();
			UserInterface.ActiveInstance = this;
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x00547CC2 File Offset: 0x00545EC2
		public void Use()
		{
			if (UserInterface.ActiveInstance != this)
			{
				UserInterface.ActiveInstance = this;
				this.Recalculate();
				return;
			}
			UserInterface.ActiveInstance = this;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x00547CDF File Offset: 0x00545EDF
		private void ImmediatelyUpdateInputPointers()
		{
			this.LeftMouse.WasDown = Main.mouseLeft;
			this.RightMouse.WasDown = Main.mouseRight;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x00547D04 File Offset: 0x00545F04
		private void ResetState()
		{
			if (!Main.dedServ)
			{
				this.GetMousePosition();
				this.ImmediatelyUpdateInputPointers();
				if (this._lastElementHover != null)
				{
					this._lastElementHover.MouseOut(new UIMouseEvent(this._lastElementHover, this.MousePosition));
				}
			}
			this.ClearPointers();
			this._lastElementHover = null;
			this._clickDisabledTimeRemaining = Math.Max(this._clickDisabledTimeRemaining, 200.0);
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x00547D6F File Offset: 0x00545F6F
		private void GetMousePosition()
		{
			this.MousePosition = Main.MouseScreen;
			if (PlayerInput.UsingGamepad)
			{
				this.MousePosition = UILinkPointNavigator.GetPosition(UILinkPointNavigator.CurrentPoint);
			}
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x00547D94 File Offset: 0x00545F94
		public void Update(GameTime time)
		{
			if (this._currentState == null)
			{
				return;
			}
			if (this._currentState != null)
			{
				this._currentState.PreUpdate();
			}
			bool flag = true;
			if (!Main.gameMenu && PlayerInput.IgnoreMouseInterface)
			{
				flag = false;
			}
			this.GetMousePosition();
			UIElement uielement = flag ? this._currentState.GetElementAt(this.MousePosition) : null;
			this._clickDisabledTimeRemaining = Math.Max(0.0, this._clickDisabledTimeRemaining - time.ElapsedGameTime.TotalMilliseconds);
			bool flag2 = this._clickDisabledTimeRemaining > 0.0;
			if (uielement != this._lastElementHover)
			{
				if (this._lastElementHover != null)
				{
					this._lastElementHover.MouseOut(new UIMouseEvent(this._lastElementHover, this.MousePosition));
				}
				if (uielement != null)
				{
					uielement.MouseOver(new UIMouseEvent(uielement, this.MousePosition));
				}
				this._lastElementHover = uielement;
			}
			if (!flag2)
			{
				this.HandleClick(this.LeftMouse, time, Main.mouseLeft && flag, uielement);
				this.HandleClick(this.RightMouse, time, Main.mouseRight && flag, uielement);
			}
			if (PlayerInput.ScrollWheelDeltaForUI != 0)
			{
				if (uielement != null)
				{
					uielement.ScrollWheel(new UIScrollWheelEvent(uielement, this.MousePosition, PlayerInput.ScrollWheelDeltaForUI));
				}
				PlayerInput.ScrollWheelDeltaForUI = 0;
			}
			if (this._currentState != null)
			{
				this._currentState.Update(time);
			}
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x00547ED8 File Offset: 0x005460D8
		private void HandleClick(UserInterface.InputPointerCache cache, GameTime time, bool isDown, UIElement mouseElement)
		{
			if (isDown && !cache.WasDown && mouseElement != null)
			{
				cache.LastDown = mouseElement;
				cache.MouseDownEvent(mouseElement, new UIMouseEvent(mouseElement, this.MousePosition));
				if (cache.LastClicked == mouseElement && time.TotalGameTime.TotalMilliseconds - cache.LastTimeDown < 500.0)
				{
					cache.DoubleClickEvent(mouseElement, new UIMouseEvent(mouseElement, this.MousePosition));
					cache.LastClicked = null;
				}
				cache.LastTimeDown = time.TotalGameTime.TotalMilliseconds;
			}
			else if (!isDown && cache.WasDown && cache.LastDown != null)
			{
				UIElement lastDown = cache.LastDown;
				if (lastDown.ContainsPoint(this.MousePosition))
				{
					cache.ClickEvent(lastDown, new UIMouseEvent(lastDown, this.MousePosition));
					cache.LastClicked = cache.LastDown;
				}
				cache.MouseUpEvent(lastDown, new UIMouseEvent(lastDown, this.MousePosition));
				cache.LastDown = null;
			}
			cache.WasDown = isDown;
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x00547FF2 File Offset: 0x005461F2
		public void Draw(SpriteBatch spriteBatch, GameTime time)
		{
			this.Use();
			if (this._currentState != null)
			{
				if (this._isStateDirty)
				{
					this._currentState.Recalculate();
					this._isStateDirty = false;
				}
				this._currentState.Draw(spriteBatch);
			}
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x00548028 File Offset: 0x00546228
		public void DrawDebugHitbox(BasicDebugDrawer drawer)
		{
			UIState currentState = this._currentState;
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x00548034 File Offset: 0x00546234
		public void SetState(UIState state)
		{
			if (state == this._currentState)
			{
				return;
			}
			if (state != null)
			{
				this.AddToHistory(state);
			}
			if (this._currentState != null)
			{
				if (this._lastElementHover != null)
				{
					this._lastElementHover.MouseOut(new UIMouseEvent(this._lastElementHover, this.MousePosition));
				}
				this._currentState.Deactivate();
			}
			this._currentState = state;
			this.ResetState();
			if (state != null)
			{
				this._isStateDirty = true;
				state.Activate();
				state.Recalculate();
			}
			this.IsVisible = (this._currentState != null);
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x005480C0 File Offset: 0x005462C0
		public void GoBack()
		{
			if (this._history.Count < 2)
			{
				return;
			}
			UIState state = this._history[this._history.Count - 2];
			this._history.RemoveRange(this._history.Count - 2, 2);
			this.SetState(state);
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x00548115 File Offset: 0x00546315
		private void AddToHistory(UIState state)
		{
			this._history.Add(state);
			if (this._history.Count > 32)
			{
				this._history.RemoveRange(0, 4);
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x0054813F File Offset: 0x0054633F
		public void Recalculate()
		{
			if (this._currentState != null)
			{
				this._currentState.Recalculate();
			}
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x00548154 File Offset: 0x00546354
		public CalculatedStyle GetDimensions()
		{
			Vector2 originalScreenSize = PlayerInput.OriginalScreenSize;
			return new CalculatedStyle(0f, 0f, originalScreenSize.X / Main.UIScale, originalScreenSize.Y / Main.UIScale);
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x0054818E File Offset: 0x0054638E
		internal void RefreshState()
		{
			if (this._currentState != null)
			{
				this._currentState.Deactivate();
			}
			this.ResetState();
			this._currentState.Activate();
			this._currentState.Recalculate();
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x005481BF File Offset: 0x005463BF
		public bool IsElementUnderMouse()
		{
			return this.IsVisible && this._lastElementHover != null && !(this._lastElementHover is UIState);
		}

		// Token: 0x04001B3C RID: 6972
		private const double DOUBLE_CLICK_TIME = 500.0;

		// Token: 0x04001B3D RID: 6973
		private const double STATE_CHANGE_CLICK_DISABLE_TIME = 200.0;

		// Token: 0x04001B3E RID: 6974
		private const int MAX_HISTORY_SIZE = 32;

		// Token: 0x04001B3F RID: 6975
		private const int HISTORY_PRUNE_SIZE = 4;

		// Token: 0x04001B40 RID: 6976
		public static UserInterface ActiveInstance = new UserInterface();

		// Token: 0x04001B41 RID: 6977
		private List<UIState> _history = new List<UIState>();

		// Token: 0x04001B42 RID: 6978
		private UserInterface.InputPointerCache LeftMouse;

		// Token: 0x04001B43 RID: 6979
		private UserInterface.InputPointerCache RightMouse;

		// Token: 0x04001B44 RID: 6980
		public Vector2 MousePosition;

		// Token: 0x04001B45 RID: 6981
		private UIElement _lastElementHover;

		// Token: 0x04001B46 RID: 6982
		private double _clickDisabledTimeRemaining;

		// Token: 0x04001B47 RID: 6983
		private bool _isStateDirty;

		// Token: 0x04001B48 RID: 6984
		public bool IsVisible;

		// Token: 0x04001B49 RID: 6985
		private UIState _currentState;

		// Token: 0x02000299 RID: 665
		// (Invoke) Token: 0x0600225F RID: 8799
		private delegate void MouseElementEvent(UIElement element, UIMouseEvent evt);

		// Token: 0x0200029A RID: 666
		private class InputPointerCache
		{
			// Token: 0x06002262 RID: 8802 RVA: 0x005481F0 File Offset: 0x005463F0
			public void Clear()
			{
				this.LastClicked = null;
				this.LastDown = null;
				this.LastTimeDown = 0.0;
			}

			// Token: 0x04001B4A RID: 6986
			public double LastTimeDown;

			// Token: 0x04001B4B RID: 6987
			public bool WasDown;

			// Token: 0x04001B4C RID: 6988
			public UIElement LastDown;

			// Token: 0x04001B4D RID: 6989
			public UIElement LastClicked;

			// Token: 0x04001B4E RID: 6990
			public UserInterface.MouseElementEvent MouseDownEvent;

			// Token: 0x04001B4F RID: 6991
			public UserInterface.MouseElementEvent MouseUpEvent;

			// Token: 0x04001B50 RID: 6992
			public UserInterface.MouseElementEvent ClickEvent;

			// Token: 0x04001B51 RID: 6993
			public UserInterface.MouseElementEvent DoubleClickEvent;
		}
	}
}
