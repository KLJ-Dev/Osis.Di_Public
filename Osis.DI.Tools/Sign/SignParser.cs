using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509.Store;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography.Pkcs;

namespace Osis.DI.Tools.Sign
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class SignParser
    {
        public static byte[] AnalyzeSignedMsg(string signedMsg, string pfxPath, string password, out string info)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string AnalyzeCmsData(string input)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static void DumpAllPfxAttributes(string pfxPath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsHex(string input)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsBase64(string input)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsDer(byte[] data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsDer(string input)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
