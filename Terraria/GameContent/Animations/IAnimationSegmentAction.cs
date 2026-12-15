using System;

namespace Terraria.GameContent.Animations
{
	// Token: 0x02000A42 RID: 2626
	public interface IAnimationSegmentAction<T>
	{
		// Token: 0x06004DEB RID: 19947
		void BindTo(T obj);

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06004DEC RID: 19948
		int ExpectedLengthOfActionInFrames { get; }

		// Token: 0x06004DED RID: 19949
		void ApplyTo(T obj, float localTimeForObj);

		// Token: 0x06004DEE RID: 19950
		void SetDelay(float delay);
	}
}
