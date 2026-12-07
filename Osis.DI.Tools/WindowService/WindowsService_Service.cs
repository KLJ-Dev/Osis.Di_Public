using System;
using System.ServiceProcess;

namespace Osis.DI.Tools.WindowsService
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    partial class WindowsService_Service : ServiceBase
    {
        public WindowsService_Service() { InitializeComponent(); }
        protected override void OnStart(string[] args)
        { throw new NotSupportedException("비공개 소스입니다."); }
        protected override void OnStop()
        { throw new NotSupportedException("비공개 소스입니다."); }
    }
}
