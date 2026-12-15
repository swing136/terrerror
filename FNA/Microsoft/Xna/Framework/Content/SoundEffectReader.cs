using System;
using System.IO;
using Microsoft.Xna.Framework.Audio;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012E RID: 302
	internal class SoundEffectReader : ContentTypeReader<SoundEffect>
	{
		// Token: 0x06001775 RID: 6005 RVA: 0x0003ADD0 File Offset: 0x00038FD0
		protected internal override SoundEffect Read(ContentReader input, SoundEffect existingInstance)
		{
			bool swap = input.platform == 'x';
			uint num = input.ReadUInt32();
			ushort num2 = SoundEffectReader.Swap(swap, input.ReadUInt16());
			ushort nChannels = SoundEffectReader.Swap(swap, input.ReadUInt16());
			uint nSamplesPerSec = SoundEffectReader.Swap(swap, input.ReadUInt32());
			uint nAvgBytesPerSec = SoundEffectReader.Swap(swap, input.ReadUInt32());
			ushort nBlockAlign = SoundEffectReader.Swap(swap, input.ReadUInt16());
			ushort wBitsPerSample = SoundEffectReader.Swap(swap, input.ReadUInt16());
			byte[] array = null;
			if (num > 16U)
			{
				ushort num3 = SoundEffectReader.Swap(swap, input.ReadUInt16());
				if (num2 == 358 && num3 == 34)
				{
					array = new byte[34];
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
						{
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt16()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt32()));
							binaryWriter.Write(input.ReadByte());
							binaryWriter.Write(input.ReadByte());
							binaryWriter.Write(SoundEffectReader.Swap(swap, input.ReadUInt16()));
						}
					}
					input.ReadBytes((int)(num - 18U - 34U));
				}
				else
				{
					input.ReadBytes((int)(num - 18U));
				}
			}
			byte[] array2 = input.ReadBytes(input.ReadInt32());
			int loopStart = input.ReadInt32();
			int loopLength = input.ReadInt32();
			input.ReadUInt32();
			return new SoundEffect(input.AssetName, array2, 0, array2.Length, array, num2, nChannels, nSamplesPerSec, nAvgBytesPerSec, nBlockAlign, wBitsPerSample, loopStart, loopLength);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0003AFE8 File Offset: 0x000391E8
		internal static ushort Swap(bool swap, ushort x)
		{
			if (swap)
			{
				return (ushort)((x >> 8 & 255) | ((int)x << 8 & 65280));
			}
			return x;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0003B003 File Offset: 0x00039203
		internal static uint Swap(bool swap, uint x)
		{
			if (swap)
			{
				return (x >> 24 & 255U) | (x >> 8 & 65280U) | (x << 8 & 16711680U) | (x << 24 & 4278190080U);
			}
			return x;
		}
	}
}
