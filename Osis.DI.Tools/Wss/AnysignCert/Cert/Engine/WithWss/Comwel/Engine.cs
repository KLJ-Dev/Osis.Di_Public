using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.Interface;
using Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.WithWss.Comwel
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class Engine : IEngine
    {
        public Engine()
        { }
        public void Connect()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string GetHarddiskCertList()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string GetMovableCertList()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool VerifyPassword(DataRow selectedRow, String password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public bool VerifyPasswordPfx(string pfxPath, string certpw)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
