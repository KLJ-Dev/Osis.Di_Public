using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Osis.DI.Tools.Wss
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class WssClient
    {
        public Dictionary<string, string> fields;
        public WssClient(string uri)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public WssClient(Uri uri)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool Connect()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string SendCommand(string cmd)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string ReceiveText()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Close()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string CreateSecWebSocketKey()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
