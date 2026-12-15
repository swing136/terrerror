using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200001E RID: 30
	public class GameComponent : IGameComponent, IUpdateable, IComparable<GameComponent>, IDisposable
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x000132C5 File Offset: 0x000114C5
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x000132CD File Offset: 0x000114CD
		public Game Game { get; private set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000132D6 File Offset: 0x000114D6
		// (set) Token: 0x06000BAD RID: 2989 RVA: 0x000132DE File Offset: 0x000114DE
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				if (this._enabled != value)
				{
					this._enabled = value;
					if (this.EnabledChanged != null)
					{
						this.EnabledChanged(this, EventArgs.Empty);
					}
					this.OnEnabledChanged(this, null);
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x00013311 File Offset: 0x00011511
		// (set) Token: 0x06000BAF RID: 2991 RVA: 0x00013319 File Offset: 0x00011519
		public int UpdateOrder
		{
			get
			{
				return this._updateOrder;
			}
			set
			{
				if (this._updateOrder != value)
				{
					this._updateOrder = value;
					if (this.UpdateOrderChanged != null)
					{
						this.UpdateOrderChanged(this, EventArgs.Empty);
					}
					this.OnUpdateOrderChanged(this, null);
				}
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000BB0 RID: 2992 RVA: 0x0001334C File Offset: 0x0001154C
		// (remove) Token: 0x06000BB1 RID: 2993 RVA: 0x00013384 File Offset: 0x00011584
		public event EventHandler<EventArgs> Disposed;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000BB2 RID: 2994 RVA: 0x000133BC File Offset: 0x000115BC
		// (remove) Token: 0x06000BB3 RID: 2995 RVA: 0x000133F4 File Offset: 0x000115F4
		public event EventHandler<EventArgs> EnabledChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000BB4 RID: 2996 RVA: 0x0001342C File Offset: 0x0001162C
		// (remove) Token: 0x06000BB5 RID: 2997 RVA: 0x00013464 File Offset: 0x00011664
		public event EventHandler<EventArgs> UpdateOrderChanged;

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00013499 File Offset: 0x00011699
		public GameComponent(Game game)
		{
			this.Game = game;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000134B0 File Offset: 0x000116B0
		~GameComponent()
		{
			this.Dispose(false);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000134E0 File Offset: 0x000116E0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000134EF File Offset: 0x000116EF
		public virtual void Initialize()
		{
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000134F1 File Offset: 0x000116F1
		public virtual void Update(GameTime gameTime)
		{
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000134F3 File Offset: 0x000116F3
		protected virtual void OnUpdateOrderChanged(object sender, EventArgs args)
		{
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000134F5 File Offset: 0x000116F5
		protected virtual void OnEnabledChanged(object sender, EventArgs args)
		{
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x000134F7 File Offset: 0x000116F7
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.Disposed != null)
			{
				this.Disposed(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00013515 File Offset: 0x00011715
		int IComparable<GameComponent>.CompareTo(GameComponent other)
		{
			return other.UpdateOrder - this.UpdateOrder;
		}

		// Token: 0x0400055D RID: 1373
		private bool _enabled = true;

		// Token: 0x0400055E RID: 1374
		private int _updateOrder;
	}
}
