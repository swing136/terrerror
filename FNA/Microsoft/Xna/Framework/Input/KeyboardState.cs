using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000067 RID: 103
	public struct KeyboardState
	{
		// Token: 0x170001C9 RID: 457
		public KeyState this[Keys key]
		{
			get
			{
				if (!this.InternalGetKey(key))
				{
					return KeyState.Up;
				}
				return KeyState.Down;
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000231D4 File Offset: 0x000213D4
		public KeyboardState(params Keys[] keys)
		{
			this.keys0 = 0U;
			this.keys1 = 0U;
			this.keys2 = 0U;
			this.keys3 = 0U;
			this.keys4 = 0U;
			this.keys5 = 0U;
			this.keys6 = 0U;
			this.keys7 = 0U;
			if (keys != null)
			{
				foreach (Keys key in keys)
				{
					this.AddPressedKey((int)key);
				}
			}
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00023238 File Offset: 0x00021438
		internal KeyboardState(List<Keys> keys)
		{
			this.keys0 = 0U;
			this.keys1 = 0U;
			this.keys2 = 0U;
			this.keys3 = 0U;
			this.keys4 = 0U;
			this.keys5 = 0U;
			this.keys6 = 0U;
			this.keys7 = 0U;
			if (keys != null)
			{
				foreach (Keys key in keys)
				{
					this.AddPressedKey((int)key);
				}
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000232C4 File Offset: 0x000214C4
		public bool IsKeyDown(Keys key)
		{
			return this.InternalGetKey(key);
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000232CD File Offset: 0x000214CD
		public bool IsKeyUp(Keys key)
		{
			return !this.InternalGetKey(key);
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x000232DC File Offset: 0x000214DC
		public Keys[] GetPressedKeys()
		{
			uint num = KeyboardState.CountBits(this.keys0) + KeyboardState.CountBits(this.keys1) + KeyboardState.CountBits(this.keys2) + KeyboardState.CountBits(this.keys3) + KeyboardState.CountBits(this.keys4) + KeyboardState.CountBits(this.keys5) + KeyboardState.CountBits(this.keys6) + KeyboardState.CountBits(this.keys7);
			if (num == 0U)
			{
				return KeyboardState.empty;
			}
			Keys[] array = new Keys[num];
			int index = 0;
			if (this.keys0 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys0, 0, array, index);
			}
			if (this.keys1 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys1, 32, array, index);
			}
			if (this.keys2 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys2, 64, array, index);
			}
			if (this.keys3 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys3, 96, array, index);
			}
			if (this.keys4 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys4, 128, array, index);
			}
			if (this.keys5 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys5, 160, array, index);
			}
			if (this.keys6 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys6, 192, array, index);
			}
			if (this.keys7 != 0U)
			{
				index = KeyboardState.AddKeysToArray(this.keys7, 224, array, index);
			}
			return array;
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00023428 File Offset: 0x00021628
		private bool InternalGetKey(Keys key)
		{
			uint num = 1U << (int)key;
			uint num2;
			switch (key >> 5)
			{
			case Keys.None:
				num2 = this.keys0;
				break;
			case (Keys)1:
				num2 = this.keys1;
				break;
			case (Keys)2:
				num2 = this.keys2;
				break;
			case (Keys)3:
				num2 = this.keys3;
				break;
			case (Keys)4:
				num2 = this.keys4;
				break;
			case (Keys)5:
				num2 = this.keys5;
				break;
			case (Keys)6:
				num2 = this.keys6;
				break;
			case (Keys)7:
				num2 = this.keys7;
				break;
			default:
				num2 = 0U;
				break;
			}
			return (num2 & num) > 0U;
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000234BC File Offset: 0x000216BC
		private void AddPressedKey(int key)
		{
			uint num = 1U << key;
			switch (key >> 5)
			{
			case 0:
				this.keys0 |= num;
				return;
			case 1:
				this.keys1 |= num;
				return;
			case 2:
				this.keys2 |= num;
				return;
			case 3:
				this.keys3 |= num;
				return;
			case 4:
				this.keys4 |= num;
				return;
			case 5:
				this.keys5 |= num;
				return;
			case 6:
				this.keys6 |= num;
				return;
			case 7:
				this.keys7 |= num;
				return;
			default:
				return;
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00023578 File Offset: 0x00021778
		private void RemovePressedKey(int key)
		{
			uint num = 1U << key;
			switch (key >> 5)
			{
			case 0:
				this.keys0 &= ~num;
				return;
			case 1:
				this.keys1 &= ~num;
				return;
			case 2:
				this.keys2 &= ~num;
				return;
			case 3:
				this.keys3 &= ~num;
				return;
			case 4:
				this.keys4 &= ~num;
				return;
			case 5:
				this.keys5 &= ~num;
				return;
			case 6:
				this.keys6 &= ~num;
				return;
			case 7:
				this.keys7 &= ~num;
				return;
			default:
				return;
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00023639 File Offset: 0x00021839
		public override int GetHashCode()
		{
			return (int)(this.keys0 ^ this.keys1 ^ this.keys2 ^ this.keys3 ^ this.keys4 ^ this.keys5 ^ this.keys6 ^ this.keys7);
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00023674 File Offset: 0x00021874
		public static bool operator ==(KeyboardState a, KeyboardState b)
		{
			return a.keys0 == b.keys0 && a.keys1 == b.keys1 && a.keys2 == b.keys2 && a.keys3 == b.keys3 && a.keys4 == b.keys4 && a.keys5 == b.keys5 && a.keys6 == b.keys6 && a.keys7 == b.keys7;
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x000236F3 File Offset: 0x000218F3
		public static bool operator !=(KeyboardState a, KeyboardState b)
		{
			return !(a == b);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x000236FF File Offset: 0x000218FF
		public override bool Equals(object obj)
		{
			return obj is KeyboardState && this == (KeyboardState)obj;
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0002371C File Offset: 0x0002191C
		private static uint CountBits(uint v)
		{
			v -= (v >> 1 & 1431655765U);
			v = (v & 858993459U) + (v >> 2 & 858993459U);
			return (v + (v >> 4) & 252645135U) * 16843009U >> 24;
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00023754 File Offset: 0x00021954
		private static int AddKeysToArray(uint keys, int offset, Keys[] pressedKeys, int index)
		{
			for (int i = 0; i < 32; i++)
			{
				if (((ulong)keys & (ulong)(1L << (i & 31))) != 0UL)
				{
					pressedKeys[index++] = (Keys)(offset + i);
				}
			}
			return index;
		}

		// Token: 0x040006B3 RID: 1715
		private uint keys0;

		// Token: 0x040006B4 RID: 1716
		private uint keys1;

		// Token: 0x040006B5 RID: 1717
		private uint keys2;

		// Token: 0x040006B6 RID: 1718
		private uint keys3;

		// Token: 0x040006B7 RID: 1719
		private uint keys4;

		// Token: 0x040006B8 RID: 1720
		private uint keys5;

		// Token: 0x040006B9 RID: 1721
		private uint keys6;

		// Token: 0x040006BA RID: 1722
		private uint keys7;

		// Token: 0x040006BB RID: 1723
		private static Keys[] empty = new Keys[0];
	}
}
