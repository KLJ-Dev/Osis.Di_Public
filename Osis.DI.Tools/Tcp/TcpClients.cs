using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Osis.DI.Tools.Tcp
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class TcpClients : TcpClient
    {
        public SslStream sslStream;
        public Dictionary<string, string> fields;
        public TcpClients() : base(AddressFamily.InterNetwork)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public TcpClients(int port) : base(AddressFamily.InterNetwork)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public TcpClients(string serverAddress, int port) : base(AddressFamily.InterNetwork)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Connect()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Dispose()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
