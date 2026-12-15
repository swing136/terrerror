using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.GameInput;
using Terraria.UI.Gamepad;

namespace Terraria.UI
{
	// Token: 0x02000245 RID: 581
	public class UserInterface
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x00520385 File Offset: 0x0051E585
		public void ClearPointers()
		{
			this.LeftMouse.Clear();
			this.RightMouse.Clear();
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x0052039D File Offset: 0x0051E59D
		public bool MouseCaptured()
		{
			return (this.LeftMouse.WasDown && this.LeftMouse.LastDown != null) || (this.RightMouse.WasDown && this.RightMouse.LastDown != null);
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x005203D8 File Offset: 0x0051E5D8
		public void ResetLasts()
		{
			if (this._lastElementHover != null)
			{
				this._lastElementHover.MouseOut(new UIMouseEvent(this._lastElementHover, this.MousePosition));
			}
			this.ClearPointers();
			this._lastElementHover = null;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0052040B File Offset: 0x0051E60B
		public void EscapeElements()
		{
			this.ResetLasts();
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x00520413 File Offset: 0x0051E613
		public UIState CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0052041C File Offset: 0x0051E61C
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

		// Token: 0x06001E9A RID: 7834 RVA: 0x0052057E File Offset: 0x0051E77E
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

		// Token: 0x06001E9B RID: 7835 RVA: 0x0052059B File Offset: 0x0051E79B
		private void ImmediatelyUpdateInputPointers()
		{
			this.LeftMouse.WasDown = Main.mouseLeft;
			this.RightMouse.WasDown = Main.mouseRight;
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x005205C0 File Offset: 0x0051E7C0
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

		// Token: 0x06001E9D RID: 7837 RVA: 0x0052062B File Offset: 0x0051E82B
		private void GetMousePosition()
		{
			this.MousePosition = Main.MouseScreen;
			if (PlayerInput.UsingGamepad)
			{
				this.MousePosition = UILinkPointNavigator.GetPosition(UILinkPointNavigator.CurrentPoint);
			}
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x00520650 File Offset: 0x0051E850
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

		// Token: 0x06001E9F RID: 7839 RVA: 0x00520794 File Offset: 0x0051E994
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

		// Token: 0x06001EA0 RID: 7840 RVA: 0x005208AE File Offset: 0x0051EAAE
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

		// Token: 0x06001EA1 RID: 7841 RVA: 0x005208E4 File Offset: 0x0051EAE4
		public void DrawDebugHitbox(BasicDebugDrawer drawer)
		{
			UIState currentState = this._currentState;
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x005208F0 File Offset: 0x0051EAF0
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

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0052097C File Offset: 0x0051EB7C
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

		// Token: 0x06001EA4 RID: 7844 RVA: 0x005209D1 File Offset: 0x0051EBD1
		private void AddToHistory(UIState state)
		{
			this._history.Add(state);
			if (this._history.Count > 32)
			{
				this._history.RemoveRange(0, 4);
			}
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x005209FB File Offset: 0x0051EBFB
		public void Recalculate()
		{
			if (this._currentState != null)
			{
				this._currentState.Recalculate();
			}
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00520A10 File Offset: 0x0051EC10
		public CalculatedStyle GetDimensions()
		{
			Vector2 originalScreenSize = PlayerInput.OriginalScreenSize;
			return new CalculatedStyle(0f, 0f, originalScreenSize.X / Main.UIScale, originalScreenSize.Y / Main.UIScale);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00520A4A File Offset: 0x0051EC4A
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

		// Token: 0x06001EA8 RID: 7848 RVA: 0x00520A7B File Offset: 0x0051EC7B
		public bool IsElementUnderMouse()
		{
			return this.IsVisible && this._lastElementHover != null && !(this._lastElementHover is UIState);
		}

		// Token: 0x040018C9 RID: 6345
		private const double DOUBLE_CLICK_TIME = 500.0;

		// Token: 0x040018CA RID: 6346
		private const double STATE_CHANGE_CLICK_DISABLE_TIME = 200.0;

		// Token: 0x040018CB RID: 6347
		private const int MAX_HISTORY_SIZE = 32;

		// Token: 0x040018CC RID: 6348
		private const int HISTORY_PRUNE_SIZE = 4;

		// Token: 0x040018CD RID: 6349
		public static UserInterface ActiveInstance = new UserInterface();

		// Token: 0x040018CE RID: 6350
		private List<UIState> _history = new List<UIState>();

		// Token: 0x040018CF RID: 6351
		private UserInterface.InputPointerCache LeftMouse;

		// Token: 0x040018D0 RID: 6352
		private UserInterface.InputPointerCache RightMouse;

		// Token: 0x040018D1 RID: 6353
		public Vector2 MousePosition;

		// Token: 0x040018D2 RID: 6354
		private UIElement _lastElementHover;

		// Token: 0x040018D3 RID: 6355
		private double _clickDisabledTimeRemaining;

		// Token: 0x040018D4 RID: 6356
		private bool _isStateDirty;

		// Token: 0x040018D5 RID: 6357
		public bool IsVisible;

		// Token: 0x040018D6 RID: 6358
		private UIState _currentState;

		// Token: 0x02000246 RID: 582
		// (Invoke) Token: 0x06001EAB RID: 7851
		private delegate void MouseElementEvent(UIElement element, UIMouseEvent evt);

		// Token: 0x02000247 RID: 583
		private class InputPointerCache
		{
			// Token: 0x06001EAE RID: 7854 RVA: 0x00520AAC File Offset: 0x0051ECAC
			public void Clear()
			{
				this.LastClicked = null;
				this.LastDown = null;
				this.LastTimeDown = 0.0;
			}

			// Token: 0x040018D7 RID: 6359
			public double LastTimeDown;

			// Token: 0x040018D8 RID: 6360
			public bool WasDown;

			// Token: 0x040018D9 RID: 6361
			public UIElement LastDown;

			// Token: 0x040018DA RID: 6362
			public UIElement LastClicked;

			// Token: 0x040018DB RID: 6363
			public UserInterface.MouseElementEvent MouseDownEvent;

			// Token: 0x040018DC RID: 6364
			public UserInterface.MouseElementEvent MouseUpEvent;

			// Token: 0x040018DD RID: 6365
			public UserInterface.MouseElementEvent ClickEvent;

			// Token: 0x040018DE RID: 6366
			public UserInterface.MouseElementEvent DoubleClickEvent;
		}
	}
}
