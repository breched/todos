namespace TodoApi.Helpers;
    
public class ErrorResult
{
    public List<string> Errors { get; set; }

    public ErrorResult()
    {
        Errors = new List<string>();
    }

    public ErrorResult(string error)
    {
        Errors = new List<string> { error };
    }

    public ErrorResult(IEnumerable<string> errors)
    {
        Errors = errors.ToList();
    }
}
