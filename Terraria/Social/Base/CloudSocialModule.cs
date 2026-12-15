using System;
using System.Collections.Generic;
using System.IO;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x02000370 RID: 880
	public abstract class CloudSocialModule : ISocialModule
	{
		// Token: 0x0600284E RID: 10318 RVA: 0x0055C63D File Offset: 0x0055A83D
		public virtual void BindTo(Preferences preferences)
		{
			preferences.OnSave += this.Configuration_OnSave;
			preferences.OnLoad += this.Configuration_OnLoad;
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x0055C663 File Offset: 0x0055A863
		private void Configuration_OnLoad(Preferences preferences)
		{
			this.EnabledByDefault = preferences.Get<bool>("CloudSavingDefault", false);
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x0055C677 File Offset: 0x0055A877
		private void Configuration_OnSave(Preferences preferences)
		{
			preferences.Put("CloudSavingDefault", this.EnabledByDefault);
		}

		// Token: 0x06002851 RID: 10321
		public abstract void Initialize();

		// Token: 0x06002852 RID: 10322
		public abstract void Shutdown();

		// Token: 0x06002853 RID: 10323
		public abstract IEnumerable<string> GetFiles();

		// Token: 0x06002854 RID: 10324
		public abstract bool Write(string path, byte[] data, int length);

		// Token: 0x06002855 RID: 10325
		public abstract void Read(string path, byte[] buffer, int length);

		// Token: 0x06002856 RID: 10326
		public abstract Stream OpenRead(string file);

		// Token: 0x06002857 RID: 10327
		public abstract bool HasFile(string path);

		// Token: 0x06002858 RID: 10328
		public abstract int GetFileSize(string path);

		// Token: 0x06002859 RID: 10329
		public abstract bool Delete(string path);

		// Token: 0x0600285A RID: 10330
		public abstract bool Forget(string path);

		// Token: 0x0600285B RID: 10331 RVA: 0x0055C690 File Offset: 0x0055A890
		public byte[] Read(string path)
		{
			byte[] array = new byte[this.GetFileSize(path)];
			this.Read(path, array, array.Length);
			return array;
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x0055C6B6 File Offset: 0x0055A8B6
		public void Read(string path, byte[] buffer)
		{
			this.Read(path, buffer, buffer.Length);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x0055C6C3 File Offset: 0x0055A8C3
		public bool Write(string path, byte[] data)
		{
			return this.Write(path, data, data.Length);
		}

		// Token: 0x0400202F RID: 8239
		public bool EnabledByDefault;
	}
}
