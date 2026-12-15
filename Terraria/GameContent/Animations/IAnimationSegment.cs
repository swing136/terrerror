using System;

namespace Terraria.GameContent.Animations
{
	// Token: 0x02000A32 RID: 2610
	public interface IAnimationSegment
	{
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06004DB1 RID: 19889
		float DedicatedTimeNeeded { get; }

		// Token: 0x06004DB2 RID: 19890
		void Draw(ref GameAnimationSegment info);
	}
}
