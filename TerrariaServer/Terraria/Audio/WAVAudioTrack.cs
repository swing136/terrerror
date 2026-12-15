using System;
using System.IO;
using Microsoft.Xna.Framework.Audio;

namespace Terraria.Audio
{
	// Token: 0x02000B34 RID: 2868
	public class WAVAudioTrack : ASoundEffectBasedAudioTrack
	{
		// Token: 0x06005312 RID: 21266 RVA: 0x006FF0C8 File Offset: 0x006FD2C8
		public WAVAudioTrack(Stream stream)
		{
			this._stream = stream;
			BinaryReader binaryReader = new BinaryReader(stream);
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			AudioChannels channels = AudioChannels.Mono;
			uint sampleRate = 0U;
			bool flag = false;
			int num = 0;
			while (!flag && num < 10)
			{
				uint num2 = binaryReader.ReadUInt32();
				int chunkSize = binaryReader.ReadInt32();
				if (num2 != 544501094U)
				{
					if (num2 == 1263424842U)
					{
						WAVAudioTrack.SkipJunk(binaryReader, chunkSize);
					}
				}
				else
				{
					binaryReader.ReadInt16();
					channels = (AudioChannels)binaryReader.ReadUInt16();
					sampleRate = binaryReader.ReadUInt32();
					binaryReader.ReadInt32();
					binaryReader.ReadInt16();
					binaryReader.ReadInt16();
					flag = true;
				}
				if (!flag)
				{
					num++;
				}
			}
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			this._streamContentStartIndex = stream.Position;
			base.CreateSoundEffect((int)sampleRate, channels);
		}

		// Token: 0x06005313 RID: 21267 RVA: 0x006FF1A0 File Offset: 0x006FD3A0
		private static void SkipJunk(BinaryReader reader, int chunkSize)
		{
			int num = chunkSize;
			if (num % 2 != 0)
			{
				num++;
			}
			reader.ReadBytes(num);
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x006FF1C0 File Offset: 0x006FD3C0
		protected override void ReadAheadPutAChunkIntoTheBuffer()
		{
			byte[] bufferToSubmit = this._bufferToSubmit;
			if (this._stream.Read(bufferToSubmit, 0, bufferToSubmit.Length) < 1)
			{
				base.Stop(AudioStopOptions.Immediate);
				return;
			}
			this._soundEffectInstance.SubmitBuffer(this._bufferToSubmit);
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x006FF200 File Offset: 0x006FD400
		public override void Reuse()
		{
			this._stream.Position = this._streamContentStartIndex;
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x006FF213 File Offset: 0x006FD413
		public override void Dispose()
		{
			this._soundEffectInstance.Dispose();
			this._stream.Dispose();
		}

		// Token: 0x04007978 RID: 31096
		private long _streamContentStartIndex = -1L;

		// Token: 0x04007979 RID: 31097
		private Stream _stream;

		// Token: 0x0400797A RID: 31098
		private const uint JUNK = 1263424842U;

		// Token: 0x0400797B RID: 31099
		private const uint FMT = 544501094U;
	}
}
