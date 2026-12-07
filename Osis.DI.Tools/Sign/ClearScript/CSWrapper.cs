using Microsoft.ClearScript.V8;
using System;

namespace Osis.DI.Tools.Sign.ClearScript
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    public class CSWrapper : IDisposable
    {
        public dynamic Script { get { throw new System.NotSupportedException("비공개 소스입니다."); } }
        public CSWrapper()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Execute(string code)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public object Evaluate(string code)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public void Dispose()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
