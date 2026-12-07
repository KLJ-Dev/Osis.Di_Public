using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;

namespace Osis.DI.Tools.Https
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class CookieTool : CookieContainer
    {
        public CookieTool() : base()
        { }
        public CookieTool(int capacity, int perDomain, int maxCookieSize) : base(capacity, perDomain, maxCookieSize)
        { }
        public List<Cookie> GetCookie(string key)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string GetAllCookies_NameValueFormat()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
