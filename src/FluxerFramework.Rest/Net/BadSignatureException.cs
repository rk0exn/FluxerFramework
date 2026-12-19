using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluxerFramework.Rest
{
    public class BadSignatureException : Exception
    {
        internal BadSignatureException(Exception innerException) : base(innerException?.Message, innerException)
        {
        }

        internal BadSignatureException() : base("Failed to verify authenticity of message: public key doesnt match signature")
        {

        }
    }
}
