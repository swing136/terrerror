using System;
using System.IO;

namespace Microsoft.Xna.Framework.Storage
{
	// Token: 0x0200003C RID: 60
	public class StorageContainer : IDisposable
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x0001F4A2 File Offset: 0x0001D6A2
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x0001F4AA File Offset: 0x0001D6AA
		public string DisplayName { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0001F4B3 File Offset: 0x0001D6B3
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x0001F4BB File Offset: 0x0001D6BB
		public bool IsDisposed { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x0001F4CC File Offset: 0x0001D6CC
		public StorageDevice StorageDevice { get; private set; }

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000E56 RID: 3670 RVA: 0x0001F4D8 File Offset: 0x0001D6D8
		// (remove) Token: 0x06000E57 RID: 3671 RVA: 0x0001F510 File Offset: 0x0001D710
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x06000E58 RID: 3672 RVA: 0x0001F548 File Offset: 0x0001D748
		internal StorageContainer(StorageDevice device, string name, string rootPath, PlayerIndex? playerIndex)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("A title name has to be provided in parameter name.");
			}
			this.StorageDevice = device;
			this.DisplayName = name;
			this.storagePath = Path.Combine(rootPath, name, (playerIndex != null) ? ("Player" + ((int)(playerIndex.Value + 1)).ToString()) : "AllPlayers");
			if (!Directory.Exists(this.storagePath))
			{
				Directory.CreateDirectory(this.storagePath);
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0001F5CD File Offset: 0x0001D7CD
		public void Dispose()
		{
			if (this.Disposing != null)
			{
				this.Disposing(this, null);
			}
			this.IsDisposed = true;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0001F5EC File Offset: 0x0001D7EC
		public void CreateDirectory(string directory)
		{
			if (string.IsNullOrEmpty(directory))
			{
				throw new ArgumentNullException("Parameter directory must contain a value.");
			}
			string path = Path.Combine(this.storagePath, directory);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0001F628 File Offset: 0x0001D828
		public Stream CreateFile(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				throw new ArgumentNullException("Parameter file must contain a value.");
			}
			return File.Create(Path.Combine(this.storagePath, file));
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0001F64E File Offset: 0x0001D84E
		public void DeleteDirectory(string directory)
		{
			if (string.IsNullOrEmpty(directory))
			{
				throw new ArgumentNullException("Parameter directory must contain a value.");
			}
			Directory.Delete(Path.Combine(this.storagePath, directory));
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0001F674 File Offset: 0x0001D874
		public void DeleteFile(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				throw new ArgumentNullException("Parameter file must contain a value.");
			}
			File.Delete(Path.Combine(this.storagePath, file));
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0001F69A File Offset: 0x0001D89A
		public bool DirectoryExists(string directory)
		{
			if (string.IsNullOrEmpty(directory))
			{
				throw new ArgumentNullException("Parameter directory must contain a value.");
			}
			return Directory.Exists(Path.Combine(this.storagePath, directory));
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0001F6C0 File Offset: 0x0001D8C0
		public bool FileExists(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				throw new ArgumentNullException("Parameter file must contain a value.");
			}
			return File.Exists(Path.Combine(this.storagePath, file));
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0001F6E8 File Offset: 0x0001D8E8
		public string[] GetDirectoryNames()
		{
			string[] directories = Directory.GetDirectories(this.storagePath);
			for (int i = 0; i < directories.Length; i++)
			{
				directories[i] = directories[i].Substring(this.storagePath.Length + 1);
			}
			return directories;
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0001F728 File Offset: 0x0001D928
		public string[] GetDirectoryNames(string searchPattern)
		{
			if (string.IsNullOrEmpty(searchPattern))
			{
				throw new ArgumentNullException("Parameter searchPattern must contain a value.");
			}
			string[] directories = Directory.GetDirectories(this.storagePath, searchPattern);
			for (int i = 0; i < directories.Length; i++)
			{
				directories[i] = directories[i].Substring(this.storagePath.Length + 1);
			}
			return directories;
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0001F77C File Offset: 0x0001D97C
		public string[] GetFileNames()
		{
			string[] files = Directory.GetFiles(this.storagePath);
			for (int i = 0; i < files.Length; i++)
			{
				files[i] = files[i].Substring(this.storagePath.Length + 1);
			}
			return files;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0001F7BC File Offset: 0x0001D9BC
		public string[] GetFileNames(string searchPattern)
		{
			if (string.IsNullOrEmpty(searchPattern))
			{
				throw new ArgumentNullException("Parameter searchPattern must contain a value.");
			}
			string[] files = Directory.GetFiles(this.storagePath, searchPattern);
			for (int i = 0; i < files.Length; i++)
			{
				files[i] = files[i].Substring(this.storagePath.Length + 1);
			}
			return files;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0001F810 File Offset: 0x0001DA10
		public Stream OpenFile(string file, FileMode fileMode)
		{
			return this.OpenFile(file, fileMode, FileAccess.ReadWrite, FileShare.ReadWrite);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0001F81C File Offset: 0x0001DA1C
		public Stream OpenFile(string file, FileMode fileMode, FileAccess fileAccess)
		{
			return this.OpenFile(file, fileMode, fileAccess, FileShare.ReadWrite);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0001F828 File Offset: 0x0001DA28
		public Stream OpenFile(string file, FileMode fileMode, FileAccess fileAccess, FileShare fileShare)
		{
			if (string.IsNullOrEmpty(file))
			{
				throw new ArgumentNullException("Parameter file must contain a value.");
			}
			return File.Open(Path.Combine(this.storagePath, file), fileMode, fileAccess, fileShare);
		}

		// Token: 0x040005E1 RID: 1505
		private readonly string storagePath;
	}
}
