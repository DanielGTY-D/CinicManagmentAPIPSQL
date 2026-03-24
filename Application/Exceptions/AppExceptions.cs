namespace Application.Exceptions;

// Clase base para todas tus excepciones
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string entity, int id)
        : base($"{entity} con id {id} no fue encontrado") { }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "No autorizado")
        : base(message) { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Acceso denegado")
        : base(message) { }
}

public class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}