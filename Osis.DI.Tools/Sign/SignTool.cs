using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Engines;
using System.Collections.Generic;

namespace Osis.DI.Tools.Sign
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class SignTool
    {
        public static AsymmetricKeyParameter GetPrivateKey(string keyFilePath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string FindKeyFile(string directoryOrFilePath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static List<string> GetPolicyOids(X509Certificate2 cert)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetSerialNumber(string certPath, bool hexVersion)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetSerialNumber(string certOrPfxPath, string password, bool hexVersion)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string PublicKeyToPem(string certPath)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetPublicKeyFromPfx(string pfxPath, string pfxPassword)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetPrivateKeyFromPfx(string pfxPath, string pfxPassword)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static AsymmetricKeyParameter PemToPublicKey(string certPemString)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] Sign(string keypath, string password, string signmsg)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignWithPfx(string pfxPath, string pw, string signmsg)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCms(string certDerPath, string keyPath, string keyPassword, string data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCms(string certDerPath, string keyPath, string keyPassword, byte[] data, string encoding)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCmsWithPfx(string pfxPath, string pfxPassword, string data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCmsWithPfx_comwel(string pfxPath, string pfxPassword, string data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCmsWithPfx(string pfxPath, string pfxPassword, byte[] data, string encoding)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCmsWithPfx_comwel(string pfxPath, string pfxPassword, byte[] data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCms_NoAttrs(string certDerPath, string keyPath, string keyPassword, string data)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] SignDataCms_NoAttrs(string certDerPath, string keyPath, string keyPassword, byte[] data, string encoding)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsKeyPairMatch(string certpath, string certPri, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsKeyPairMatch(AsymmetricKeyParameter publicKey, AsymmetricKeyParameter privateKey)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool VerifyPrivateKeyPassword(string keyFilePath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static DateTime GetPfxNotAfterDate(string pfxPath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool VerifyPfxPassword(string pfxPath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetRValue(string privateKeyPath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] ExtractVidRandomFromPkcs8(string keyFilePath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] ExtractVidRandomFromPkcs8(byte[] pkcs8Bytes)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static byte[] ExtractVidRandomFromPfx(string pfxPath, string password)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string ConvertHexVersion(string str)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string ConvertHexVersion(Org.BouncyCastle.Math.BigInteger bigInteger)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
