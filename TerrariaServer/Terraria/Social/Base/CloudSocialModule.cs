using System;
using System.Collections.Generic;
using System.IO;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x0200031E RID: 798
	public abstract class CloudSocialModule : ISocialModule
	{
		// Token: 0x060024A4 RID: 9380 RVA: 0x00534F77 File Offset: 0x00533177
		public virtual void BindTo(Preferences preferences)
		{
			preferences.OnSave += this.Configuration_OnSave;
			preferences.OnLoad += this.Configuration_OnLoad;
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x00534F9D File Offset: 0x0053319D
		private void Configuration_OnLoad(Preferences preferences)
		{
			this.EnabledByDefault = preferences.Get<bool>("CloudSavingDefault", false);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x00534FB1 File Offset: 0x005331B1
		private void Configuration_OnSave(Preferences preferences)
		{
			preferences.Put("CloudSavingDefault", this.EnabledByDefault);
		}

		// Token: 0x060024A7 RID: 9383
		public abstract void Initialize();

		// Token: 0x060024A8 RID: 9384
		public abstract void Shutdown();

		// Token: 0x060024A9 RID: 9385
		public abstract IEnumerable<string> GetFiles();

		// Token: 0x060024AA RID: 9386
		public abstract bool Write(string path, byte[] data, int length);

		// Token: 0x060024AB RID: 9387
		public abstract void Read(string path, byte[] buffer, int length);

		// Token: 0x060024AC RID: 9388
		public abstract Stream OpenRead(string file);

		// Token: 0x060024AD RID: 9389
		public abstract bool HasFile(string path);

		// Token: 0x060024AE RID: 9390
		public abstract int GetFileSize(string path);

		// Token: 0x060024AF RID: 9391
		public abstract bool Delete(string path);

		// Token: 0x060024B0 RID: 9392
		public abstract bool Forget(string path);

		// Token: 0x060024B1 RID: 9393 RVA: 0x00534FCC File Offset: 0x005331CC
		public byte[] Read(string path)
		{
			byte[] array = new byte[this.GetFileSize(path)];
			this.Read(path, array, array.Length);
			return array;
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00534FF2 File Offset: 0x005331F2
		public void Read(string path, byte[] buffer)
		{
			this.Read(path, buffer, buffer.Length);
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x00534FFF File Offset: 0x005331FF
		public bool Write(string path, byte[] data)
		{
			return this.Write(path, data, data.Length);
		}

		// Token: 0x04001DBC RID: 7612
		public bool EnabledByDefault;
	}
}
