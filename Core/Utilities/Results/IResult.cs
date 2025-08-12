
namespace Core.Utilities.Results
{
    //Temel Void Fonksionlar İçin Kullanılır
    public interface IResult
    {
        bool Success { get; }
        string Message { get; }
    }
}
