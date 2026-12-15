using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x0200014C RID: 332
	public struct AudioCategory : IEquatable<AudioCategory>
	{
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x0003CB7B File Offset: 0x0003AD7B
		public string Name
		{
			get
			{
				return this.INTERNAL_name;
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0003CB83 File Offset: 0x0003AD83
		internal AudioCategory(AudioEngine engine, ushort category, string name)
		{
			this.parent = engine;
			this.index = category;
			this.INTERNAL_name = name;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0003CB9C File Offset: 0x0003AD9C
		public void Pause()
		{
			object gcSync = this.parent.gcSync;
			lock (gcSync)
			{
				if (!this.parent.IsDisposed)
				{
					FAudio.FACTAudioEngine_Pause(this.parent.handle, this.index, 1);
				}
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0003CC04 File Offset: 0x0003AE04
		public void Resume()
		{
			object gcSync = this.parent.gcSync;
			lock (gcSync)
			{
				if (!this.parent.IsDisposed)
				{
					FAudio.FACTAudioEngine_Pause(this.parent.handle, this.index, 0);
				}
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0003CC6C File Offset: 0x0003AE6C
		public void SetVolume(float volume)
		{
			object gcSync = this.parent.gcSync;
			lock (gcSync)
			{
				if (!this.parent.IsDisposed)
				{
					FAudio.FACTAudioEngine_SetVolume(this.parent.handle, this.index, volume);
				}
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0003CCD4 File Offset: 0x0003AED4
		public void Stop(AudioStopOptions options)
		{
			object gcSync = this.parent.gcSync;
			lock (gcSync)
			{
				if (!this.parent.IsDisposed)
				{
					FAudio.FACTAudioEngine_Stop(this.parent.handle, this.index, (options == AudioStopOptions.Immediate) ? 1U : 0U);
				}
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0003CD40 File Offset: 0x0003AF40
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0003CD4D File Offset: 0x0003AF4D
		public bool Equals(AudioCategory other)
		{
			return this.GetHashCode() == other.GetHashCode();
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0003CD6A File Offset: 0x0003AF6A
		public override bool Equals(object obj)
		{
			return obj is AudioCategory && this.Equals((AudioCategory)obj);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0003CD82 File Offset: 0x0003AF82
		public static bool operator ==(AudioCategory value1, AudioCategory value2)
		{
			return value1.Equals(value2);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0003CD8C File Offset: 0x0003AF8C
		public static bool operator !=(AudioCategory value1, AudioCategory value2)
		{
			return !value1.Equals(value2);
		}

		// Token: 0x04000AE8 RID: 2792
		private string INTERNAL_name;

		// Token: 0x04000AE9 RID: 2793
		private AudioEngine parent;

		// Token: 0x04000AEA RID: 2794
		private ushort index;
	}
}
