using System;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x0200006F RID: 111
	public struct GestureSample
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0002442B File Offset: 0x0002262B
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x00024433 File Offset: 0x00022633
		public Vector2 Delta { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0002443C File Offset: 0x0002263C
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x00024444 File Offset: 0x00022644
		public Vector2 Delta2 { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0002444D File Offset: 0x0002264D
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x00024455 File Offset: 0x00022655
		public GestureType GestureType { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0002445E File Offset: 0x0002265E
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x00024466 File Offset: 0x00022666
		public Vector2 Position { get; private set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0002446F File Offset: 0x0002266F
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x00024477 File Offset: 0x00022677
		public Vector2 Position2 { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00024480 File Offset: 0x00022680
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x00024488 File Offset: 0x00022688
		public TimeSpan Timestamp { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00024491 File Offset: 0x00022691
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x00024499 File Offset: 0x00022699
		public int FingerIdEXT { get; private set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x000244A2 File Offset: 0x000226A2
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x000244AA File Offset: 0x000226AA
		public int FingerId2EXT { get; private set; }

		// Token: 0x060010C7 RID: 4295 RVA: 0x000244B4 File Offset: 0x000226B4
		public GestureSample(GestureType gestureType, TimeSpan timestamp, Vector2 position, Vector2 position2, Vector2 delta, Vector2 delta2)
		{
			this = default(GestureSample);
			this.GestureType = gestureType;
			this.Timestamp = timestamp;
			this.Position = position;
			this.Position2 = position2;
			this.Delta = delta;
			this.Delta2 = delta2;
			this.FingerIdEXT = -1;
			this.FingerId2EXT = -1;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00024504 File Offset: 0x00022704
		internal GestureSample(GestureType gestureType, TimeSpan timestamp, Vector2 position, Vector2 position2, Vector2 delta, Vector2 delta2, int fingerId, int fingerId2)
		{
			this = default(GestureSample);
			this.GestureType = gestureType;
			this.Timestamp = timestamp;
			this.Position = position;
			this.Position2 = position2;
			this.Delta = delta;
			this.Delta2 = delta2;
			this.FingerIdEXT = fingerId;
			this.FingerId2EXT = fingerId2;
		}
	}
}
