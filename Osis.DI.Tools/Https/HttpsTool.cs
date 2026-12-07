using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Osis.DI.Tools.Https
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class HttpsTool
    {
        public string Url;
        public Headers Header;
        public CookieTool CookieTool;
        public string Body;
        public HttpsTool() { }
        public HttpsTool(string url) { Url = url; }
        public string Send(bool onlyresponse = true)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string Send(string body, bool onlyresponse=true)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Download(string downloadPath)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Download(string targeturl, string downloadPath)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
