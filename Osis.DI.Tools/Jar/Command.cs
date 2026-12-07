using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Osis.DI.Tools.Jar
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class Command
    {
        public static string sEOF = "<EOF>";
        public string dataType;
        public string appCd;
        public string svcCd;
        public string cmdCd;
        public Command()
        { }
        public Command(string cmdStr)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Load(string cmdStr)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public override string ToString()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string getCommandStr(string service, string command)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string getCommandStr(string service, string command, string singleArg)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string getCommandStr(string service, string command, List<string> args)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
