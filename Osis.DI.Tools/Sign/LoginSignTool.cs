// 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
using System;
using System.Collections.Generic;
namespace Osis.DI.Tools.Sign
{
    public static class LoginSignTool
    {
        public static List<object> CreateHometaxParameters(string pkcEncSsn, string pubCKeyPath, string pvCKeyPath, string password)
        { throw new NotSupportedException("비공개 소스입니다."); }
        public static void CreateNpsSignature(string certinfo, string certpw, string signdata, out string sign_msg, out string vidrandom)
        { throw new NotSupportedException("비공개 소스입니다."); }
        public static void CreateComwelSignature(string certinfo, string certpw, string signdata, string certpem, string id_num, out string sign_msg, out string vid_msg)
        { throw new NotSupportedException("비공개 소스입니다."); }
        public static string ValidateCertificate(string certInfo, string certPw)
        { throw new NotSupportedException("비공개 소스입니다."); }
    }
}
