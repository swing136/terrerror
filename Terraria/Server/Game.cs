using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Server
{
	// Token: 0x0200010C RID: 268
	public class Game : IDisposable
	{
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public GameComponentCollection Components
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x0007EC93 File Offset: 0x0007CE93
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x0000B7AA File Offset: 0x000099AA
		public ContentManager Content
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public GraphicsDevice GraphicsDevice
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x004FE6F9 File Offset: 0x004FC8F9
		// (set) Token: 0x060018A1 RID: 6305 RVA: 0x0000B7AA File Offset: 0x000099AA
		public TimeSpan InactiveSleepTime
		{
			get
			{
				return TimeSpan.Zero;
			}
			set
			{
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x0003AE5D File Offset: 0x0003905D
		public bool IsActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x0003AE5D File Offset: 0x0003905D
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x0000B7AA File Offset: 0x000099AA
		public bool IsFixedTimeStep
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x0000B7AA File Offset: 0x000099AA
		public bool IsMouseVisible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public LaunchParameters LaunchParameters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public GameServiceContainer Services
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x004FE6F9 File Offset: 0x004FC8F9
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x0000B7AA File Offset: 0x000099AA
		public TimeSpan TargetElapsedTime
		{
			get
			{
				return TimeSpan.Zero;
			}
			set
			{
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public GameWindow Window
		{
			get
			{
				return null;
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060018AC RID: 6316 RVA: 0x004FE700 File Offset: 0x004FC900
		// (remove) Token: 0x060018AD RID: 6317 RVA: 0x004FE738 File Offset: 0x004FC938
		public event EventHandler<EventArgs> Activated;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060018AE RID: 6318 RVA: 0x004FE770 File Offset: 0x004FC970
		// (remove) Token: 0x060018AF RID: 6319 RVA: 0x004FE7A8 File Offset: 0x004FC9A8
		public event EventHandler<EventArgs> Deactivated;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060018B0 RID: 6320 RVA: 0x004FE7E0 File Offset: 0x004FC9E0
		// (remove) Token: 0x060018B1 RID: 6321 RVA: 0x004FE818 File Offset: 0x004FCA18
		public event EventHandler<EventArgs> Disposed;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060018B2 RID: 6322 RVA: 0x004FE850 File Offset: 0x004FCA50
		// (remove) Token: 0x060018B3 RID: 6323 RVA: 0x004FE888 File Offset: 0x004FCA88
		public event EventHandler<EventArgs> Exiting;

		// Token: 0x060018B4 RID: 6324 RVA: 0x0003AE5D File Offset: 0x0003905D
		protected virtual bool BeginDraw()
		{
			return true;
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void BeginRun()
		{
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Dispose()
		{
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void Draw(GameTime gameTime)
		{
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void EndDraw()
		{
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void EndRun()
		{
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Exit()
		{
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void Initialize()
		{
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void LoadContent()
		{
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void OnActivated(object sender, EventArgs args)
		{
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void OnDeactivated(object sender, EventArgs args)
		{
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void OnExiting(object sender, EventArgs args)
		{
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ResetElapsedTime()
		{
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Run()
		{
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void RunOneFrame()
		{
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0003AE5D File Offset: 0x0003905D
		protected virtual bool ShowMissingRequirementMessage(Exception exception)
		{
			return true;
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void SuppressDraw()
		{
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Tick()
		{
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void UnloadContent()
		{
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0000B7AA File Offset: 0x000099AA
		protected virtual void Update(GameTime gameTime)
		{
		}
	}
}
