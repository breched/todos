namespace TodoApi.Models.Auth;

public class RegisterResult
{
    public AuthResponse? Response { get; private init; }

    public string? Error { get; private init; }

    public bool Succeeded => Response is not null;

    public static RegisterResult Success(AuthResponse response) => new() { Response = response };

    public static RegisterResult Failure(string error) => new() { Error = error };
}
