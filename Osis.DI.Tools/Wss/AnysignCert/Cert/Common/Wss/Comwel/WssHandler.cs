using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class WssHandler
    {
        public void Connect()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string GetHarddiskCertList()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string GetMovableCertList()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string VerifyPassword(string cn, string ou, string o, string c, string serialnumber, string certpw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string SignDataCMS(string cn, string ou, string o, string c, string serialnumber, string certpw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string VerifyPasswordPfx(string pfxPath, string certpw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string SignDataWithPFX(string pfxPath, string certpw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string importCertFromPFX(string pfxPath, string pfxPw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string AfterAllPfx(string id_num, string pfxPath, string pfxPw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string AfterAll(string cn, string ou, string o, string c, string serialnumber, string certpw, string id_num)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
