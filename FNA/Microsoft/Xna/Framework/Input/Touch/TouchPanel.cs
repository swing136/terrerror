using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x02000074 RID: 116
	public static class TouchPanel
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0002489F File Offset: 0x00022A9F
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x000248A6 File Offset: 0x00022AA6
		public static int DisplayWidth { get; set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x000248AE File Offset: 0x00022AAE
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x000248B5 File Offset: 0x00022AB5
		public static int DisplayHeight { get; set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x000248BD File Offset: 0x00022ABD
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x000248C4 File Offset: 0x00022AC4
		public static DisplayOrientation DisplayOrientation { get; set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x000248CC File Offset: 0x00022ACC
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x000248D3 File Offset: 0x00022AD3
		public static GestureType EnabledGestures { get; set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x000248DB File Offset: 0x00022ADB
		public static bool IsGestureAvailable
		{
			get
			{
				return TouchPanel.gestures.Count > 0;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x000248EA File Offset: 0x00022AEA
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x000248F1 File Offset: 0x00022AF1
		public static IntPtr WindowHandle { get; set; }

		// Token: 0x060010F5 RID: 4341 RVA: 0x000248F9 File Offset: 0x00022AF9
		public static TouchPanelCapabilities GetCapabilities()
		{
			return FNAPlatform.GetTouchCapabilities();
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00024908 File Offset: 0x00022B08
		public static TouchCollection GetState()
		{
			TouchPanel.validTouches.Clear();
			for (int i = 0; i < 8; i++)
			{
				if (TouchPanel.touches[i].State != TouchLocationState.Invalid)
				{
					TouchPanel.validTouches.Add(TouchPanel.touches[i]);
				}
			}
			return new TouchCollection(TouchPanel.validTouches.ToArray());
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00024961 File Offset: 0x00022B61
		public static GestureSample ReadGesture()
		{
			if (TouchPanel.gestures.Count == 0)
			{
				throw new InvalidOperationException();
			}
			return TouchPanel.gestures.Dequeue();
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0002497F File Offset: 0x00022B7F
		internal static void EnqueueGesture(GestureSample gesture)
		{
			TouchPanel.gestures.Enqueue(gesture);
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0002498C File Offset: 0x00022B8C
		internal static void INTERNAL_onTouchEvent(int fingerId, TouchLocationState state, float x, float y, float dx, float dy)
		{
			Vector2 touchPosition = new Vector2((float)Math.Round((double)(x * (float)TouchPanel.DisplayWidth)), (float)Math.Round((double)(y * (float)TouchPanel.DisplayHeight)));
			switch (state)
			{
			case TouchLocationState.Released:
				GestureDetector.OnReleased(fingerId, touchPosition);
				return;
			case TouchLocationState.Pressed:
				GestureDetector.OnPressed(fingerId, touchPosition);
				return;
			case TouchLocationState.Moved:
			{
				Vector2 delta = new Vector2((float)Math.Round((double)(dx * (float)TouchPanel.DisplayWidth)), (float)Math.Round((double)(dy * (float)TouchPanel.DisplayHeight)));
				GestureDetector.OnMoved(fingerId, touchPosition, delta);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x00024A14 File Offset: 0x00022C14
		internal static void SetFinger(int index, int fingerId, Vector2 fingerPos)
		{
			if (fingerId == -1)
			{
				if (TouchPanel.prevTouches[index].State != TouchLocationState.Invalid && TouchPanel.prevTouches[index].State != TouchLocationState.Released)
				{
					TouchPanel.touches[index] = new TouchLocation(TouchPanel.prevTouches[index].Id, TouchLocationState.Released, TouchPanel.prevTouches[index].Position, TouchPanel.prevTouches[index].State, TouchPanel.prevTouches[index].Position);
					return;
				}
				TouchPanel.touches[index] = new TouchLocation(-1, TouchLocationState.Invalid, Vector2.Zero);
				return;
			}
			else
			{
				if (TouchPanel.prevTouches[index].State == TouchLocationState.Invalid)
				{
					TouchPanel.touches[index] = new TouchLocation(fingerId, TouchLocationState.Pressed, fingerPos);
					return;
				}
				TouchPanel.touches[index] = new TouchLocation(fingerId, TouchLocationState.Moved, fingerPos, TouchPanel.prevTouches[index].State, TouchPanel.prevTouches[index].Position);
				return;
			}
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x00024B10 File Offset: 0x00022D10
		internal static void Update()
		{
			GestureDetector.OnUpdate();
			TouchPanel.touches.CopyTo(TouchPanel.prevTouches, 0);
			FNAPlatform.UpdateTouchPanelState();
		}

		// Token: 0x040007A0 RID: 1952
		internal const int MAX_TOUCHES = 8;

		// Token: 0x040007A1 RID: 1953
		internal const int NO_FINGER = -1;

		// Token: 0x040007A7 RID: 1959
		internal static bool TouchDeviceExists;

		// Token: 0x040007A8 RID: 1960
		private static Queue<GestureSample> gestures = new Queue<GestureSample>();

		// Token: 0x040007A9 RID: 1961
		private static TouchLocation[] touches = new TouchLocation[8];

		// Token: 0x040007AA RID: 1962
		private static TouchLocation[] prevTouches = new TouchLocation[8];

		// Token: 0x040007AB RID: 1963
		private static List<TouchLocation> validTouches = new List<TouchLocation>();
	}
}
