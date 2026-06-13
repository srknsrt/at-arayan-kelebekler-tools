using System;

namespace AtArayanKelebeklerTools.Exceptions;

public class MappingException : Exception
{
    public MappingException(string message) : base(message)
    {
    }
}