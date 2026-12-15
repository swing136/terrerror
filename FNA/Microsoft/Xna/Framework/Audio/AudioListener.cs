using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000150 RID: 336
	public class AudioListener
	{
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x0003D7E8 File Offset: 0x0003B9E8
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x0003D820 File Offset: 0x0003BA20
		public Vector3 Forward
		{
			get
			{
				return new Vector3(this.listenerData.OrientFront.x, this.listenerData.OrientFront.y, -this.listenerData.OrientFront.z);
			}
			set
			{
				this.listenerData.OrientFront.x = value.X;
				this.listenerData.OrientFront.y = value.Y;
				this.listenerData.OrientFront.z = -value.Z;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x0003D870 File Offset: 0x0003BA70
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x0003D8A8 File Offset: 0x0003BAA8
		public Vector3 Position
		{
			get
			{
				return new Vector3(this.listenerData.Position.x, this.listenerData.Position.y, -this.listenerData.Position.z);
			}
			set
			{
				this.listenerData.Position.x = value.X;
				this.listenerData.Position.y = value.Y;
				this.listenerData.Position.z = -value.Z;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0003D8F8 File Offset: 0x0003BAF8
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x0003D930 File Offset: 0x0003BB30
		public Vector3 Up
		{
			get
			{
				return new Vector3(this.listenerData.OrientTop.x, this.listenerData.OrientTop.y, -this.listenerData.OrientTop.z);
			}
			set
			{
				this.listenerData.OrientTop.x = value.X;
				this.listenerData.OrientTop.y = value.Y;
				this.listenerData.OrientTop.z = -value.Z;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0003D980 File Offset: 0x0003BB80
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0003D9B8 File Offset: 0x0003BBB8
		public Vector3 Velocity
		{
			get
			{
				return new Vector3(this.listenerData.Velocity.x, this.listenerData.Velocity.y, -this.listenerData.Velocity.z);
			}
			set
			{
				this.listenerData.Velocity.x = value.X;
				this.listenerData.Velocity.y = value.Y;
				this.listenerData.Velocity.z = -value.Z;
			}
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0003DA08 File Offset: 0x0003BC08
		public AudioListener()
		{
			this.listenerData = default(FAudio.F3DAUDIO_LISTENER);
			this.Forward = Vector3.Forward;
			this.Position = Vector3.Zero;
			this.Up = Vector3.Up;
			this.Velocity = Vector3.Zero;
			this.listenerData.pCone = IntPtr.Zero;
		}

		// Token: 0x04000AFE RID: 2814
		internal FAudio.F3DAUDIO_LISTENER listenerData;
	}
}
