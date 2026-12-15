using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;

namespace Microsoft.Xna.Framework.Content.Pipeline.Audio
{
	// Token: 0x0200007D RID: 125
	public class AudioContent : ContentItem, IDisposable
	{
		// Token: 0x0600021C RID: 540 RVA: 0x0000F0B0 File Offset: 0x0000E4B0
		public AudioContent(string audioFileName, AudioFileType audioFileType)
		{
			this.fileType = audioFileType;
			this.fileName = audioFileName;
			UnsafeNativeMethods.AudioHelper.LoadAudioHelper();
			this.Open();
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000F0DC File Offset: 0x0000E4DC
		~AudioContent()
		{
			this.Dispose(false);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000F118 File Offset: 0x0000E518
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000F134 File Offset: 0x0000E534
		[SuppressMessage("Microsoft.Usage", "CA1801")]
		private void Dispose(bool disposing)
		{
			if (!this.IsDisposed)
			{
				this.Close();
				UnsafeNativeMethods.AudioHelper.FreeAudioHelper();
			}
			this.disposed = true;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000F15C File Offset: 0x0000E55C
		private bool IsDisposed
		{
			get
			{
				return this.disposed;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000F170 File Offset: 0x0000E570
		[ContentSerializer(AllowNull = false)]
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000F184 File Offset: 0x0000E584
		public AudioFileType FileType
		{
			get
			{
				return this.fileType;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000F198 File Offset: 0x0000E598
		private void Open()
		{
			if (this.fileHandle == IntPtr.Zero)
			{
				if (UnsafeNativeMethods.AudioHelper.OpenAudioFile((int)this.fileType, this.fileName, ref this.fileHandle) != 0U)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioFileOpenFailed, new object[]
					{
						Path.GetFileName(this.fileName)
					}), base.Identity);
				}
				this.UpdateFormat();
				int num = (int)this.duration.TotalMilliseconds;
				if (UnsafeNativeMethods.AudioHelper.GetDuration(this.fileHandle, ref num) != 0U)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioDurationInvalid, new object[0]), base.Identity);
				}
				this.duration = TimeSpan.FromMilliseconds((double)num);
				UnsafeNativeMethods.AudioHelper.GetLoopInfo(this.fileHandle, ref this.loopStart, ref this.loopLength);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000F26C File Offset: 0x0000E66C
		private void UpdateFormat()
		{
			int num = 0;
			if (UnsafeNativeMethods.AudioHelper.GetFormatSize(this.fileHandle, ref num) != 0U || num == 0)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioFormatReadFailed, new object[]
				{
					Path.GetFileName(this.fileName)
				}));
			}
			byte[] array = new byte[num];
			if (UnsafeNativeMethods.AudioHelper.GetFormat(this.fileHandle, array, num) != 0U)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioFormatReadFailed, new object[]
				{
					Path.GetFileName(this.fileName)
				}));
			}
			this.format = new AudioFormat(array);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000F308 File Offset: 0x0000E708
		private void Close()
		{
			if (this.fileHandle != IntPtr.Zero)
			{
				if (UnsafeNativeMethods.AudioHelper.CloseAudioFile(this.fileHandle) != 0U)
				{
					throw new PipelineException(string.Format(CultureInfo.CurrentCulture, Resources.FileCloseFailed, new object[]
					{
						Path.GetFileName(this.fileName)
					}));
				}
				this.fileHandle = IntPtr.Zero;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000F36C File Offset: 0x0000E76C
		public void ConvertFormat(ConversionFormat formatType, ConversionQuality quality, string targetFileName)
		{
			uint num = UnsafeNativeMethods.AudioHelper.ConvertFormat(this.fileHandle, (int)formatType, (int)quality, targetFileName);
			if (num != 0U)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.AudioFormatConversionFailed, new object[]
				{
					Path.GetFileName(this.fileName),
					formatType
				});
				if (num == 2343370754U)
				{
					text = text + " " + string.Format(CultureInfo.CurrentCulture, Resources.AudioFileIsDRMProtected, new object[]
					{
						Path.GetFileName(this.fileName)
					});
				}
				else if (num == 2343370755U)
				{
					text = text + " " + string.Format(CultureInfo.CurrentCulture, Resources.AudioFormatIsUnsupported, new object[]
					{
						Path.GetFileName(this.fileName)
					});
				}
				throw new InvalidContentException(text);
			}
			this.UpdateFormat();
			int num2 = (int)this.duration.TotalMilliseconds;
			if (UnsafeNativeMethods.AudioHelper.GetDuration(this.fileHandle, ref num2) != 0U)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioDurationInvalid, new object[0]), base.Identity);
			}
			this.duration = TimeSpan.FromMilliseconds((double)num2);
			UnsafeNativeMethods.AudioHelper.GetLoopInfo(this.fileHandle, ref this.loopStart, ref this.loopLength);
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000F4A8 File Offset: 0x0000E8A8
		public AudioFormat Format
		{
			get
			{
				return this.format;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000F4BC File Offset: 0x0000E8BC
		public ReadOnlyCollection<byte> Data
		{
			get
			{
				int num = 0;
				if (UnsafeNativeMethods.AudioHelper.GetDataSize(this.fileHandle, ref num) != 0U || num == 0)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioDataReadFailed, new object[]
					{
						Path.GetFileName(this.fileName)
					}));
				}
				byte[] array = new byte[num];
				if (UnsafeNativeMethods.AudioHelper.GetData(this.fileHandle, array, num) != 0U)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.AudioDataReadFailed, new object[]
					{
						Path.GetFileName(this.fileName)
					}));
				}
				return new ReadOnlyCollection<byte>(array);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000F550 File Offset: 0x0000E950
		public TimeSpan Duration
		{
			get
			{
				return this.duration;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000F564 File Offset: 0x0000E964
		public int LoopStart
		{
			get
			{
				return this.loopStart;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000F578 File Offset: 0x0000E978
		public int LoopLength
		{
			get
			{
				return this.loopLength;
			}
		}

		// Token: 0x0400015E RID: 350
		private bool disposed;

		// Token: 0x0400015F RID: 351
		private AudioFileType fileType;

		// Token: 0x04000160 RID: 352
		private string fileName;

		// Token: 0x04000161 RID: 353
		private IntPtr fileHandle;

		// Token: 0x04000162 RID: 354
		private AudioFormat format;

		// Token: 0x04000163 RID: 355
		private TimeSpan duration;

		// Token: 0x04000164 RID: 356
		private int loopStart;

		// Token: 0x04000165 RID: 357
		private int loopLength;
	}
}
