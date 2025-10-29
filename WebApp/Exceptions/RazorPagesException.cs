using Microsoft.AspNetCore.Mvc;

namespace WebApp.Exceptions;

public abstract class RazorPagesException : Exception
{
    public abstract IActionResult PageResult { get; }

    public RazorPagesException() : base()
    {
    }

    public RazorPagesException(string message) : base(message)
    {
    }
}

public class RazorPagesValidationException : RazorPagesException
{
    public override IActionResult PageResult => new BadRequestResult();
    
    public RazorPagesValidationException() : base()
    {
    }
    
    public RazorPagesValidationException(string message) : base(message)
    {
    }
}

public class RazorPagesNotFoundException : RazorPagesException
{
    public override IActionResult PageResult => new NotFoundResult();
    
    public RazorPagesNotFoundException() : base()
    {
    }
    
    public RazorPagesNotFoundException(string message) : base(message)
    {
    }
}