// 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
using System;
using System.Data;
using Osis.DI.Con.Cert.Engine.Interface;
namespace Osis.DI.Con.Cert.Engine.WithoutWss
{
    public class Engine : IEngine
    {
        public void Connect() { }
        public string GetHarddiskCertList() { throw new NotSupportedException("비공개 소스입니다."); }
        public string GetMovableCertList() { throw new NotSupportedException("비공개 소스입니다."); }
        public bool VerifyPassword(DataRow selectedRow, String password) { throw new NotSupportedException("비공개 소스입니다."); }
        public bool VerifyPasswordPfx(string pfxPath, string certpw) { throw new NotSupportedException("비공개 소스입니다."); }
    }
}
