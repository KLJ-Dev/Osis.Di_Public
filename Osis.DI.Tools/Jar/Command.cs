using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Osis.DI.Tools.Jar
{
    /* 명령 예시의 실제 테스트 데이터는 공개하지 않습니다. */
    /* 명령 예시의 실제 테스트 데이터는 공개하지 않습니다. */
    public class Command
    {
        public static string sEOF = "<EOF>";
        private string cmdStr;
        public string dataType;
        public string appCd;
        public string svcCd;
        public string cmdCd;       

        public Command() { }
        public Command(string cmdStr)
        {
            try
            {
                Load(cmdStr);
            }
            catch
            {
                throw;
            }
        }

        //  Request Parameters 외에는 전부 List<string> args에 넣는다.
        public void Load(string cmdStr)
        {
            this.cmdStr = cmdStr;
            if (string.IsNullOrWhiteSpace(cmdStr))
                throw new ArgumentException("명령 문자열이 비어 있습니다.");

            if (cmdStr.EndsWith(sEOF))
                cmdStr = cmdStr.Substring(0, cmdStr.Length - sEOF.Length);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(cmdStr);
            XmlNode root = xmlDoc.DocumentElement;
            this.dataType = root.SelectSingleNode("dataType")?.InnerText;
            this.appCd = root.SelectSingleNode("CommandInfo")?.InnerText;
            this.svcCd = root.SelectSingleNode("svcCd")?.InnerText.ToUpper();
            this.cmdCd = root.SelectSingleNode("cmdCd")?.InnerText.ToUpper();
        }

        public override string ToString()
        {
            return this.cmdStr;
        }


        private static string RootContainer(string service, string command, string args)
        {
            return $"<root>{service}{command}{args}</root>";
        }

        private static string GetServiceStr(string service)
        {
            return $"<svcCd>{service.ToLower()}</svcCd>";
        }

        private static string GetCommandStr(string command)
        {
            return $"<cmdCd>{command.ToLower()}</cmdCd>";
        }

        private static string GetArgsStr(List<string> args)
        {
            StringBuilder sArgs = new StringBuilder("<args>");
            if (args != null && args.Count != 0)
            {
                foreach (string arg in args)
                {
                    string singleArg = GetArgStr(arg);
                    if (!string.IsNullOrEmpty(singleArg))
                        sArgs.Append(singleArg);
                }
            }
            sArgs.Append("</args>");
            return sArgs.ToString();
        }

        private static string GetArgStr(string arg)
        {
            if (!string.IsNullOrEmpty(arg))
            {
                return $"<arg>{arg}</arg>";
            }
            return string.Empty;
        }

        public static string getCommandStr(string service, string command)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgsStr(null)) + sEOF;
            return sCommand;
        }

        public static string getCommandStr(string service, string command, string singleArg)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgStr(singleArg)) + sEOF;
            return sCommand;
        }

        public static string getCommandStr(string service, string command, List<string> args)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgsStr(args)) + sEOF;
            return sCommand;
        }
    }
}
