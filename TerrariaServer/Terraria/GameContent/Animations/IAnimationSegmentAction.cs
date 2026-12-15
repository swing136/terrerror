using System;

namespace Terraria.GameContent.Animations
{
	// Token: 0x020009E6 RID: 2534
	public interface IAnimationSegmentAction<T>
	{
		// Token: 0x06004C3E RID: 19518
		void BindTo(T obj);

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06004C3F RID: 19519
		int ExpectedLengthOfActionInFrames { get; }

		// Token: 0x06004C40 RID: 19520
		void ApplyTo(T obj, float localTimeForObj);

		// Token: 0x06004C41 RID: 19521
		void SetDelay(float delay);
	}
}
