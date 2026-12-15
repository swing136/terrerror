using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Server
{
	// Token: 0x02000321 RID: 801
	public class Game : IDisposable
	{
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x00323B1B File Offset: 0x00321D1B
		public GameComponentCollection Components
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x00323B1B File Offset: 0x00321D1B
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x0001997E File Offset: 0x00017B7E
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x00323B1B File Offset: 0x00321D1B
		public GraphicsDevice GraphicsDevice
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x004F91D7 File Offset: 0x004F73D7
		// (set) Token: 0x060024D0 RID: 9424 RVA: 0x0001997E File Offset: 0x00017B7E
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x0012871C File Offset: 0x0012691C
		public bool IsActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x0012871C File Offset: 0x0012691C
		// (set) Token: 0x060024D3 RID: 9427 RVA: 0x0001997E File Offset: 0x00017B7E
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x001D13AB File Offset: 0x001CF5AB
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x0001997E File Offset: 0x00017B7E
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

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x00323B1B File Offset: 0x00321D1B
		public LaunchParameters LaunchParameters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x00323B1B File Offset: 0x00321D1B
		public GameServiceContainer Services
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x004F91D7 File Offset: 0x004F73D7
		// (set) Token: 0x060024D9 RID: 9433 RVA: 0x0001997E File Offset: 0x00017B7E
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x00323B1B File Offset: 0x00321D1B
		public GameWindow Window
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060024DB RID: 9435 RVA: 0x0053500C File Offset: 0x0053320C
		// (remove) Token: 0x060024DC RID: 9436 RVA: 0x00535044 File Offset: 0x00533244
		public event EventHandler<EventArgs> Activated;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060024DD RID: 9437 RVA: 0x0053507C File Offset: 0x0053327C
		// (remove) Token: 0x060024DE RID: 9438 RVA: 0x005350B4 File Offset: 0x005332B4
		public event EventHandler<EventArgs> Deactivated;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060024DF RID: 9439 RVA: 0x005350EC File Offset: 0x005332EC
		// (remove) Token: 0x060024E0 RID: 9440 RVA: 0x00535124 File Offset: 0x00533324
		public event EventHandler<EventArgs> Disposed;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060024E1 RID: 9441 RVA: 0x0053515C File Offset: 0x0053335C
		// (remove) Token: 0x060024E2 RID: 9442 RVA: 0x00535194 File Offset: 0x00533394
		public event EventHandler<EventArgs> Exiting;

		// Token: 0x060024E3 RID: 9443 RVA: 0x0012871C File Offset: 0x0012691C
		protected virtual bool BeginDraw()
		{
			return true;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void BeginRun()
		{
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Dispose()
		{
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void Draw(GameTime gameTime)
		{
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void EndDraw()
		{
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void EndRun()
		{
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Exit()
		{
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void Initialize()
		{
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void LoadContent()
		{
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void OnActivated(object sender, EventArgs args)
		{
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void OnDeactivated(object sender, EventArgs args)
		{
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void OnExiting(object sender, EventArgs args)
		{
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ResetElapsedTime()
		{
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Run()
		{
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0001997E File Offset: 0x00017B7E
		public void RunOneFrame()
		{
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0012871C File Offset: 0x0012691C
		protected virtual bool ShowMissingRequirementMessage(Exception exception)
		{
			return true;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0001997E File Offset: 0x00017B7E
		public void SuppressDraw()
		{
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Tick()
		{
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void UnloadContent()
		{
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0001997E File Offset: 0x00017B7E
		protected virtual void Update(GameTime gameTime)
		{
		}
	}
}
