using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF8 RID: 2808
	public struct PlacementHook
	{
		// Token: 0x06005154 RID: 20820 RVA: 0x006F8FED File Offset: 0x006F71ED
		public PlacementHook(PlacementHook.HookFormat hook, int badReturn, int badResponse, bool processedCoordinates)
		{
			this.hook = hook;
			this.badResponse = badResponse;
			this.badReturn = badReturn;
			this.processedCoordinates = processedCoordinates;
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x006F900C File Offset: 0x006F720C
		public static bool operator ==(PlacementHook first, PlacementHook second)
		{
			return first.hook == second.hook && first.badResponse == second.badResponse && first.badReturn == second.badReturn && first.processedCoordinates == second.processedCoordinates;
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x006F9058 File Offset: 0x006F7258
		public static bool operator !=(PlacementHook first, PlacementHook second)
		{
			return first.hook != second.hook || first.badResponse != second.badResponse || first.badReturn != second.badReturn || first.processedCoordinates != second.processedCoordinates;
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x006F90A7 File Offset: 0x006F72A7
		public override bool Equals(object obj)
		{
			return obj is PlacementHook && this == (PlacementHook)obj;
		}

		// Token: 0x06005158 RID: 20824 RVA: 0x006F90C4 File Offset: 0x006F72C4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040078AE RID: 30894
		public PlacementHook.HookFormat hook;

		// Token: 0x040078AF RID: 30895
		public int badReturn;

		// Token: 0x040078B0 RID: 30896
		public int badResponse;

		// Token: 0x040078B1 RID: 30897
		public bool processedCoordinates;

		// Token: 0x040078B2 RID: 30898
		public static PlacementHook Empty = new PlacementHook(null, 0, 0, false);

		// Token: 0x040078B3 RID: 30899
		public const int Response_AllInvalid = 0;

		// Token: 0x02000AF9 RID: 2809
		// (Invoke) Token: 0x0600515B RID: 20827
		public delegate int HookFormat(int x, int y, int type, int style, int direction, int alternate);
	}
}
