using System;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework;
using ReLogic.Localization.IME;

namespace ReLogic.OS
{
	// Token: 0x02000005 RID: 5
	public abstract class Platform
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002223 File Offset: 0x00000423
		public static bool IsWindows
		{
			get
			{
				return Platform.Current.Type == PlatformType.Windows;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002232 File Offset: 0x00000432
		public static bool IsOSX
		{
			get
			{
				return Platform.Current.Type == PlatformType.OSX;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002241 File Offset: 0x00000441
		public static bool IsLinux
		{
			get
			{
				return Platform.Current.Type == PlatformType.Linux;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002250 File Offset: 0x00000450
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002258 File Offset: 0x00000458
		public PlatformIme Ime { get; private set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000227E File Offset: 0x0000047E
		public string Clipboard
		{
			get
			{
				string clipboard = this.GetClipboard();
				return Platform.SanitizeClipboardText(clipboard);
			}
			set
			{
				this.SetClipboard(value);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002287 File Offset: 0x00000487
		public Platform(PlatformType type)
		{
			this.Type = type;
			this.Ime = new UnsupportedPlatformIme();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000022A1 File Offset: 0x000004A1
		public void InitializeIme(IntPtr windowHandle)
		{
			if (this.Ime != null)
			{
				this.Ime.Dispose();
			}
			this.Ime = this.CreateIme(windowHandle);
		}

		// Token: 0x06000017 RID: 23
		protected abstract PlatformIme CreateIme(IntPtr windowHandle);

		// Token: 0x06000018 RID: 24 RVA: 0x000022C3 File Offset: 0x000004C3
		public string GetStoragePath(string subfolder)
		{
			return Path.Combine(this.GetStoragePath(), subfolder);
		}

		// Token: 0x06000019 RID: 25
		public abstract string GetStoragePath();

		// Token: 0x0600001A RID: 26
		protected abstract string GetClipboard();

		// Token: 0x0600001B RID: 27
		protected abstract void SetClipboard(string text);

		// Token: 0x0600001C RID: 28 RVA: 0x000022D4 File Offset: 0x000004D4
		private static string SanitizeClipboardText(string clipboardText)
		{
			StringBuilder stringBuilder = new StringBuilder(clipboardText.Length);
			for (int i = 0; i < clipboardText.Length; i++)
			{
				if (clipboardText[i] >= ' ' && clipboardText[i] != '\u007f')
				{
					stringBuilder.Append(clipboardText[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002328 File Offset: 0x00000528
		public virtual void SetWindowUnicodeTitle(GameWindow window, string title)
		{
			window.Title = title;
		}

		// Token: 0x0400000B RID: 11
		public static readonly Platform Current = new WindowsPlatform();

		// Token: 0x0400000C RID: 12
		public readonly PlatformType Type;
	}
}
