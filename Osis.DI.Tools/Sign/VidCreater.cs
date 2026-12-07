using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Osis.DI.Tools.Sign;

namespace Osis.DI.Tools.Sign
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    internal class VidCreater
    {
        public string CreateVid(string signKeyPath, string signPubKeyPath, string password, string idn, string serverPemStr)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public string CreateVid(string PfxPath, string password, string idn, string serverPemStr)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        internal static byte[] BuildVidPlaintext(string idn, byte[] random)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        internal static byte[] EncryptSeedCbc(byte[] key, byte[] plain)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
