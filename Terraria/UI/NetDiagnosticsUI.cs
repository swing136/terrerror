using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.UI
{
	// Token: 0x02000276 RID: 630
	public class NetDiagnosticsUI : INetDiagnosticsUI
	{
		// Token: 0x060020F1 RID: 8433 RVA: 0x00538E24 File Offset: 0x00537024
		public void Reset()
		{
			this.bytesRecv = 0;
			this.bytesRecvLast = 0;
			this.bytesSent = 0;
			this.bytesSentLast = 0;
			for (int i = 0; i < this._counterByMessageId.Length; i++)
			{
				this._counterByMessageId[i].Reset();
			}
			this._counterByModuleId.Clear();
			this._counterByMessageId[10].exemptFromBadScoreTest = true;
			this._counterByMessageId[82].exemptFromBadScoreTest = true;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x00538EAA File Offset: 0x005370AA
		public void CountReadMessage(int messageId, int messageLength)
		{
			Interlocked.Add(ref this.bytesRecv, messageLength);
			this._counterByMessageId[messageId].CountReadMessage(messageLength);
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x00538ECB File Offset: 0x005370CB
		public void CountSentMessage(int messageId, int messageLength)
		{
			Interlocked.Add(ref this.bytesSent, messageLength);
			this._counterByMessageId[messageId].CountSentMessage(messageLength);
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x00538EEC File Offset: 0x005370EC
		public void CountReadModuleMessage(int moduleMessageId, int messageLength)
		{
			NetDiagnosticsUI.CounterForMessage value;
			this._counterByModuleId.TryGetValue(moduleMessageId, out value);
			value.CountReadMessage(messageLength);
			this._counterByModuleId[moduleMessageId] = value;
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x00538F20 File Offset: 0x00537120
		public void CountSentModuleMessage(int moduleMessageId, int messageLength)
		{
			NetDiagnosticsUI.CounterForMessage value;
			this._counterByModuleId.TryGetValue(moduleMessageId, out value);
			value.CountSentMessage(messageLength);
			this._counterByModuleId[moduleMessageId] = value;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x00538F51 File Offset: 0x00537151
		public void RotateSendRecvCounters()
		{
			this.bytesRecvLast = Interlocked.Exchange(ref this.bytesRecv, 0);
			this.bytesSentLast = Interlocked.Exchange(ref this.bytesSent, 0);
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x00538F7B File Offset: 0x0053717B
		public void GetLastSentRecvBytes(out int sent, out int recv)
		{
			sent = this.bytesSentLast;
			recv = this.bytesRecvLast;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00538F94 File Offset: 0x00537194
		public void Draw(SpriteBatch spriteBatch)
		{
			Utils.DrawBorderString(Main.spriteBatch, "Packet Stats (bytes) F8 to hide", new Vector2(800f, 80f), Color.White, 1f, 0f, 0f, -1);
			int num = this._counterByMessageId.Length + this._counterByModuleId.Count;
			for (int i = 0; i <= num / 51; i++)
			{
				Utils.DrawInvBG(spriteBatch, 190 + 400 * i, 110, 390, 683, default(Color));
			}
			Vector2 position;
			for (int j = 0; j < this._counterByMessageId.Length; j++)
			{
				int num2 = j / 51;
				int num3 = j - num2 * 51;
				position.X = (float)(200 + num2 * 400);
				position.Y = (float)(120 + num3 * 13);
				this.DrawCounter(spriteBatch, ref this._counterByMessageId[j], j.ToString(), position);
			}
			int num4 = this._counterByMessageId.Length + 1;
			foreach (KeyValuePair<int, NetDiagnosticsUI.CounterForMessage> keyValuePair in this._counterByModuleId)
			{
				int num5 = num4 / 51;
				int num6 = num4 - num5 * 51;
				position.X = (float)(200 + num5 * 400);
				position.Y = (float)(120 + num6 * 13);
				NetDiagnosticsUI.CounterForMessage value = keyValuePair.Value;
				this.DrawCounter(spriteBatch, ref value, ".." + keyValuePair.Key.ToString(), position);
				num4++;
			}
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x00539140 File Offset: 0x00537340
		private void DrawCounter(SpriteBatch spriteBatch, ref NetDiagnosticsUI.CounterForMessage counter, string title, Vector2 position)
		{
			if (!counter.exemptFromBadScoreTest)
			{
				if (this._highestFoundReadCount < counter.timesReceived)
				{
					this._highestFoundReadCount = counter.timesReceived;
				}
				if (this._highestFoundReadBytes < counter.bytesReceived)
				{
					this._highestFoundReadBytes = counter.bytesReceived;
				}
			}
			Vector2 pos = position;
			string text = title + ": ";
			float num = Utils.Remap((float)counter.bytesReceived, 0f, (float)this._highestFoundReadBytes, 0f, 1f, true);
			Color color = Main.hslToRgb(0.3f * (1f - num), 1f, 0.5f, byte.MaxValue);
			if (counter.exemptFromBadScoreTest)
			{
				color = Color.White;
			}
			string text2 = text;
			this.DrawText(spriteBatch, text2, pos, color);
			pos.X += 30f;
			text2 = "rx:" + string.Format("{0,0}", counter.timesReceived);
			this.DrawText(spriteBatch, text2, pos, color);
			pos.X += 70f;
			text2 = string.Format("{0,0}", counter.bytesReceived);
			this.DrawText(spriteBatch, text2, pos, color);
			pos.X += 70f;
			text2 = text;
			this.DrawText(spriteBatch, text2, pos, color);
			pos.X += 30f;
			text2 = "tx:" + string.Format("{0,0}", counter.timesSent);
			this.DrawText(spriteBatch, text2, pos, color);
			pos.X += 70f;
			text2 = string.Format("{0,0}", counter.bytesSent);
			this.DrawText(spriteBatch, text2, pos, color);
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x005392EC File Offset: 0x005374EC
		private void DrawText(SpriteBatch spriteBatch, string text, Vector2 pos, Color color)
		{
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, text, pos, color, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x04001A66 RID: 6758
		private NetDiagnosticsUI.CounterForMessage[] _counterByMessageId = new NetDiagnosticsUI.CounterForMessage[(int)(MessageID.Count + 1)];

		// Token: 0x04001A67 RID: 6759
		private Dictionary<int, NetDiagnosticsUI.CounterForMessage> _counterByModuleId = new Dictionary<int, NetDiagnosticsUI.CounterForMessage>();

		// Token: 0x04001A68 RID: 6760
		private volatile int bytesRecv;

		// Token: 0x04001A69 RID: 6761
		private volatile int bytesRecvLast;

		// Token: 0x04001A6A RID: 6762
		private volatile int bytesSent;

		// Token: 0x04001A6B RID: 6763
		private volatile int bytesSentLast;

		// Token: 0x04001A6C RID: 6764
		private int _highestFoundReadBytes = 1;

		// Token: 0x04001A6D RID: 6765
		private int _highestFoundReadCount = 1;

		// Token: 0x02000277 RID: 631
		private struct CounterForMessage
		{
			// Token: 0x060020FC RID: 8444 RVA: 0x00539357 File Offset: 0x00537557
			public void Reset()
			{
				this.timesReceived = 0;
				this.timesSent = 0;
				this.bytesReceived = 0;
				this.bytesSent = 0;
			}

			// Token: 0x060020FD RID: 8445 RVA: 0x00539375 File Offset: 0x00537575
			public void CountReadMessage(int messageLength)
			{
				this.timesReceived++;
				this.bytesReceived += messageLength;
			}

			// Token: 0x060020FE RID: 8446 RVA: 0x00539393 File Offset: 0x00537593
			public void CountSentMessage(int messageLength)
			{
				this.timesSent++;
				this.bytesSent += messageLength;
			}

			// Token: 0x04001A6E RID: 6766
			public int timesReceived;

			// Token: 0x04001A6F RID: 6767
			public int timesSent;

			// Token: 0x04001A70 RID: 6768
			public int bytesReceived;

			// Token: 0x04001A71 RID: 6769
			public int bytesSent;

			// Token: 0x04001A72 RID: 6770
			public bool exemptFromBadScoreTest;
		}
	}
}
