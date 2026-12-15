using System;
using System.IO;
using System.Text;

namespace ReLogic.IO
{
	// Token: 0x0200000A RID: 10
	public class ConsoleOutputMirror : IDisposable
	{
		// Token: 0x06000038 RID: 56 RVA: 0x000027DC File Offset: 0x000009DC
		public static void ToFile(string path)
		{
			if (ConsoleOutputMirror._instance != null)
			{
				ConsoleOutputMirror._instance.Dispose();
				ConsoleOutputMirror._instance = null;
			}
			try
			{
				ConsoleOutputMirror._instance = new ConsoleOutputMirror(path);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Unable to bind console output to file: {0}\r\nException: {1}", path, ex.ToString());
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002834 File Offset: 0x00000A34
		private ConsoleOutputMirror(string path)
		{
			this._oldConsoleOutput = Console.Out;
			Directory.CreateDirectory(Directory.GetParent(path).FullName);
			this._fileStream = File.Create(path);
			this._fileWriter = new StreamWriter(this._fileStream)
			{
				AutoFlush = true
			};
			this._newConsoleOutput = new ConsoleOutputMirror.DoubleWriter(this._fileWriter, this._oldConsoleOutput);
			Console.SetOut(this._newConsoleOutput);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000028AC File Offset: 0x00000AAC
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (disposing)
				{
					Console.SetOut(this._oldConsoleOutput);
					if (this._fileWriter != null)
					{
						this._fileWriter.Flush();
						this._fileWriter.Close();
						this._fileWriter = null;
					}
					if (this._fileStream != null)
					{
						this._fileStream.Close();
						this._fileStream = null;
					}
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002915 File Offset: 0x00000B15
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0400001B RID: 27
		private static ConsoleOutputMirror _instance;

		// Token: 0x0400001C RID: 28
		private FileStream _fileStream;

		// Token: 0x0400001D RID: 29
		private StreamWriter _fileWriter;

		// Token: 0x0400001E RID: 30
		private TextWriter _newConsoleOutput;

		// Token: 0x0400001F RID: 31
		private TextWriter _oldConsoleOutput;

		// Token: 0x04000020 RID: 32
		private bool disposedValue;

		// Token: 0x0200000B RID: 11
		private class DoubleWriter : TextWriter
		{
			// Token: 0x0600003C RID: 60 RVA: 0x0000291E File Offset: 0x00000B1E
			public DoubleWriter(TextWriter first, TextWriter second)
			{
				this._first = first;
				this._second = second;
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600003D RID: 61 RVA: 0x00002934 File Offset: 0x00000B34
			public override Encoding Encoding
			{
				get
				{
					return this._first.Encoding;
				}
			}

			// Token: 0x0600003E RID: 62 RVA: 0x00002941 File Offset: 0x00000B41
			public override void Flush()
			{
				this._first.Flush();
				this._second.Flush();
			}

			// Token: 0x0600003F RID: 63 RVA: 0x00002959 File Offset: 0x00000B59
			public override void Write(char value)
			{
				this._first.Write(value);
				this._second.Write(value);
			}

			// Token: 0x04000021 RID: 33
			private TextWriter _first;

			// Token: 0x04000022 RID: 34
			private TextWriter _second;
		}
	}
}
