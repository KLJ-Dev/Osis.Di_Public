using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;

namespace Osis.DI.Tools.Jar//    Adp = Adapter 이다.
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class Adapter_Jar
    {
        public Adapter_Jar(Dictionary<string,object> dicCon)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public Adapter_Jar(Dictionary<string, object> dicCon, int port)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Connect()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string command(string cmd)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string command(string cmd, bool afterdispose)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void dispose()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
