using System;

namespace SaasBase.Core.Exceptions;

public class SaasException : Exception
{
    public SaasException(string message) : base(message)
    {
    }
}
