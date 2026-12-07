using System;
using System.Text.RegularExpressions;

namespace Osis.DI.Tools.Lang
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class LangTool
    {
        public enum CaseMode { Original, Upper, Lower }
        public static string Normalize( string value, CaseMode caseMode = CaseMode.Original, string seperator = null)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
