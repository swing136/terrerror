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
	// Token: 0x02000235 RID: 565
	public class NetDiagnosticsUI : INetDiagnosticsUI
	{
		// Token: 0x06001E10 RID: 7696 RVA: 0x0051E810 File Offset: 0x0051CA10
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

		// Token: 0x06001E11 RID: 7697 RVA: 0x0051E896 File Offset: 0x0051CA96
		public void CountReadMessage(int messageId, int messageLength)
		{
			Interlocked.Add(ref this.bytesRecv, messageLength);
			this._counterByMessageId[messageId].CountReadMessage(messageLength);
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x0051E8B7 File Offset: 0x0051CAB7
		public void CountSentMessage(int messageId, int messageLength)
		{
			Interlocked.Add(ref this.bytesSent, messageLength);
			this._counterByMessageId[messageId].CountSentMessage(messageLength);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x0051E8D8 File Offset: 0x0051CAD8
		public void CountReadModuleMessage(int moduleMessageId, int messageLength)
		{
			NetDiagnosticsUI.CounterForMessage value;
			this._counterByModuleId.TryGetValue(moduleMessageId, out value);
			value.CountReadMessage(messageLength);
			this._counterByModuleId[moduleMessageId] = value;
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x0051E90C File Offset: 0x0051CB0C
		public void CountSentModuleMessage(int moduleMessageId, int messageLength)
		{
			NetDiagnosticsUI.CounterForMessage value;
			this._counterByModuleId.TryGetValue(moduleMessageId, out value);
			value.CountSentMessage(messageLength);
			this._counterByModuleId[moduleMessageId] = value;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x0051E93D File Offset: 0x0051CB3D
		public void RotateSendRecvCounters()
		{
			this.bytesRecvLast = Interlocked.Exchange(ref this.bytesRecv, 0);
			this.bytesSentLast = Interlocked.Exchange(ref this.bytesSent, 0);
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x0051E967 File Offset: 0x0051CB67
		public void GetLastSentRecvBytes(out int sent, out int recv)
		{
			sent = this.bytesSentLast;
			recv = this.bytesRecvLast;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x0051E980 File Offset: 0x0051CB80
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

		// Token: 0x06001E18 RID: 7704 RVA: 0x0051EB2C File Offset: 0x0051CD2C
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

		// Token: 0x06001E19 RID: 7705 RVA: 0x0051ECD8 File Offset: 0x0051CED8
		private void DrawText(SpriteBatch spriteBatch, string text, Vector2 pos, Color color)
		{
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, text, pos, color, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x0400187A RID: 6266
		private NetDiagnosticsUI.CounterForMessage[] _counterByMessageId = new NetDiagnosticsUI.CounterForMessage[(int)(MessageID.Count + 1)];

		// Token: 0x0400187B RID: 6267
		private Dictionary<int, NetDiagnosticsUI.CounterForMessage> _counterByModuleId = new Dictionary<int, NetDiagnosticsUI.CounterForMessage>();

		// Token: 0x0400187C RID: 6268
		private volatile int bytesRecv;

		// Token: 0x0400187D RID: 6269
		private volatile int bytesRecvLast;

		// Token: 0x0400187E RID: 6270
		private volatile int bytesSent;

		// Token: 0x0400187F RID: 6271
		private volatile int bytesSentLast;

		// Token: 0x04001880 RID: 6272
		private int _highestFoundReadBytes = 1;

		// Token: 0x04001881 RID: 6273
		private int _highestFoundReadCount = 1;

		// Token: 0x02000236 RID: 566
		private struct CounterForMessage
		{
			// Token: 0x06001E1B RID: 7707 RVA: 0x0051ED43 File Offset: 0x0051CF43
			public void Reset()
			{
				this.timesReceived = 0;
				this.timesSent = 0;
				this.bytesReceived = 0;
				this.bytesSent = 0;
			}

			// Token: 0x06001E1C RID: 7708 RVA: 0x0051ED61 File Offset: 0x0051CF61
			public void CountReadMessage(int messageLength)
			{
				this.timesReceived++;
				this.bytesReceived += messageLength;
			}

			// Token: 0x06001E1D RID: 7709 RVA: 0x0051ED7F File Offset: 0x0051CF7F
			public void CountSentMessage(int messageLength)
			{
				this.timesSent++;
				this.bytesSent += messageLength;
			}

			// Token: 0x04001882 RID: 6274
			public int timesReceived;

			// Token: 0x04001883 RID: 6275
			public int timesSent;

			// Token: 0x04001884 RID: 6276
			public int bytesReceived;

			// Token: 0x04001885 RID: 6277
			public int bytesSent;

			// Token: 0x04001886 RID: 6278
			public bool exemptFromBadScoreTest;
		}
	}
}
