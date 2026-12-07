using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml;

namespace Osis.DI.Tools.WindowsService
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class WindowsService_Checker
    {
        public WindowsService_Checker(Dictionary<string, object> dicInfo)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool UpdateUpdtr()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool NeedUpdate()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }

    public static class WebRequestExtensions
    {
        public static HttpWebRequest WithMethod(this WebRequest req, string method)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
