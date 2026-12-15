using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE5 RID: 2789
	public struct PlacementHook
	{
		// Token: 0x0600505C RID: 20572 RVA: 0x006D7660 File Offset: 0x006D5860
		public PlacementHook(PlacementHook.HookFormat hook, int badReturn, int badResponse, bool processedCoordinates)
		{
			this.hook = hook;
			this.badResponse = badResponse;
			this.badReturn = badReturn;
			this.processedCoordinates = processedCoordinates;
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x006D7680 File Offset: 0x006D5880
		public static bool operator ==(PlacementHook first, PlacementHook second)
		{
			return first.hook == second.hook && first.badResponse == second.badResponse && first.badReturn == second.badReturn && first.processedCoordinates == second.processedCoordinates;
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x006D76CC File Offset: 0x006D58CC
		public static bool operator !=(PlacementHook first, PlacementHook second)
		{
			return first.hook != second.hook || first.badResponse != second.badResponse || first.badReturn != second.badReturn || first.processedCoordinates != second.processedCoordinates;
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x006D771B File Offset: 0x006D591B
		public override bool Equals(object obj)
		{
			return obj is PlacementHook && this == (PlacementHook)obj;
		}

		// Token: 0x06005060 RID: 20576 RVA: 0x006D7738 File Offset: 0x006D5938
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040077A6 RID: 30630
		public PlacementHook.HookFormat hook;

		// Token: 0x040077A7 RID: 30631
		public int badReturn;

		// Token: 0x040077A8 RID: 30632
		public int badResponse;

		// Token: 0x040077A9 RID: 30633
		public bool processedCoordinates;

		// Token: 0x040077AA RID: 30634
		public static PlacementHook Empty = new PlacementHook(null, 0, 0, false);

		// Token: 0x040077AB RID: 30635
		public const int Response_AllInvalid = 0;

		// Token: 0x02000AE6 RID: 2790
		// (Invoke) Token: 0x06005063 RID: 20579
		public delegate int HookFormat(int x, int y, int type, int style, int direction, int alternate);
	}
}
