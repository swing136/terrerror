using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000022 RID: 34
	public class GameTime
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x000137B3 File Offset: 0x000119B3
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000137BB File Offset: 0x000119BB
		public TimeSpan TotalGameTime { get; internal set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000137C4 File Offset: 0x000119C4
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x000137CC File Offset: 0x000119CC
		public TimeSpan ElapsedGameTime { get; internal set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x000137D5 File Offset: 0x000119D5
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x000137DD File Offset: 0x000119DD
		public bool IsRunningSlowly { get; internal set; }

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000137E6 File Offset: 0x000119E6
		public GameTime()
		{
			this.TotalGameTime = TimeSpan.Zero;
			this.ElapsedGameTime = TimeSpan.Zero;
			this.IsRunningSlowly = false;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001380B File Offset: 0x00011A0B
		public GameTime(TimeSpan totalGameTime, TimeSpan elapsedGameTime)
		{
			this.TotalGameTime = totalGameTime;
			this.ElapsedGameTime = elapsedGameTime;
			this.IsRunningSlowly = false;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00013828 File Offset: 0x00011A28
		public GameTime(TimeSpan totalRealTime, TimeSpan elapsedRealTime, bool isRunningSlowly)
		{
			this.TotalGameTime = totalRealTime;
			this.ElapsedGameTime = elapsedRealTime;
			this.IsRunningSlowly = isRunningSlowly;
		}
	}
}
