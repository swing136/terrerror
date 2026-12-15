using System;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x02000070 RID: 112
	[Flags]
	public enum GestureType
	{
		// Token: 0x0400078A RID: 1930
		None = 0,
		// Token: 0x0400078B RID: 1931
		Tap = 1,
		// Token: 0x0400078C RID: 1932
		DoubleTap = 2,
		// Token: 0x0400078D RID: 1933
		Hold = 4,
		// Token: 0x0400078E RID: 1934
		HorizontalDrag = 8,
		// Token: 0x0400078F RID: 1935
		VerticalDrag = 16,
		// Token: 0x04000790 RID: 1936
		FreeDrag = 32,
		// Token: 0x04000791 RID: 1937
		Pinch = 64,
		// Token: 0x04000792 RID: 1938
		Flick = 128,
		// Token: 0x04000793 RID: 1939
		DragComplete = 256,
		// Token: 0x04000794 RID: 1940
		PinchComplete = 512
	}
}
