using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.WindowsService
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    class WindowsService_ChkrTcpServer : Osis.DI.Tools.Tcp.TcpServer
    {
        public WindowsService_ChkrTcpServer(Dictionary<string, object> dicInfo, int port, WindowsService_LogWriter logger, string statusLogPath) : base(port)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public new void Start()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public new void Stop()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool UpdateUpdtr()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool NeedUpdate()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        protected override string HandleCommand(string command, out bool close)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
