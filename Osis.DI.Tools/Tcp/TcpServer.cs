using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Osis.DI.Tools.Tcp
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public abstract class TcpServer
    {
        public readonly IPAddress ipAddress = IPAddress.Loopback;
        public readonly int port;
        protected TcpServer(int port)
        { this.port = port; }
        public void Start()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Stop()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        protected abstract string HandleCommand(string command, out bool close);
    }
}
