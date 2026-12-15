using System;
using System.Runtime.InteropServices;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200009D RID: 157
	public abstract class GraphicsResource : IDisposable
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0002E16B File Offset: 0x0002C36B
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x0002E174 File Offset: 0x0002C374
		public GraphicsDevice GraphicsDevice
		{
			get
			{
				return this.graphicsDevice;
			}
			internal set
			{
				if (this.graphicsDevice == value)
				{
					return;
				}
				if (this.graphicsDevice != null && this.selfReference.IsAllocated && this.graphicsDevice.RemoveResourceReference(this.selfReference))
				{
					this.selfReference.Free();
				}
				this.graphicsDevice = value;
				this.selfReference = GCHandle.Alloc(this, GCHandleType.Weak);
				this.graphicsDevice.AddResourceReference(this.selfReference);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x0002E1E3 File Offset: 0x0002C3E3
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x0002E1EB File Offset: 0x0002C3EB
		public bool IsDisposed { get; private set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x0002E1F4 File Offset: 0x0002C3F4
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x0002E1FC File Offset: 0x0002C3FC
		public virtual string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x0002E205 File Offset: 0x0002C405
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x0002E20D File Offset: 0x0002C40D
		public object Tag { get; set; }

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600138E RID: 5006 RVA: 0x0002E218 File Offset: 0x0002C418
		// (remove) Token: 0x0600138F RID: 5007 RVA: 0x0002E250 File Offset: 0x0002C450
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x06001390 RID: 5008 RVA: 0x0002E285 File Offset: 0x0002C485
		internal GraphicsResource()
		{
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0002E290 File Offset: 0x0002C490
		~GraphicsResource()
		{
			if (!this.IsDisposed && this.graphicsDevice != null && !this.graphicsDevice.IsDisposed)
			{
				this.Dispose(false);
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0002E2DC File Offset: 0x0002C4DC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0002E2EB File Offset: 0x0002C4EB
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.Name))
			{
				return this.Name;
			}
			return base.ToString();
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0002E307 File Offset: 0x0002C507
		protected internal virtual void GraphicsDeviceResetting()
		{
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x0002E309 File Offset: 0x0002C509
		protected internal virtual bool IsHarmlessToLeakInstance
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0002E30C File Offset: 0x0002C50C
		protected virtual void Dispose(bool disposing)
		{
			if (!this.IsDisposed)
			{
				if (disposing && this.Disposing != null)
				{
					this.Disposing(this, EventArgs.Empty);
				}
				if (this.graphicsDevice != null && this.selfReference.IsAllocated && this.graphicsDevice.RemoveResourceReference(this.selfReference))
				{
					this.selfReference.Free();
				}
				this.IsDisposed = true;
			}
		}

		// Token: 0x040008F8 RID: 2296
		protected string _Name;

		// Token: 0x040008FA RID: 2298
		private GCHandle selfReference;

		// Token: 0x040008FB RID: 2299
		private GraphicsDevice graphicsDevice;
	}
}
