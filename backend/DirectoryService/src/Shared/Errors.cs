using System.Collections;
namespace Shared;

public class Errors : IEnumerable<Errorr>
{
    private readonly List<Errorr> _Errorr;
    public Errors(IEnumerable<Errorr> Errorr)
    {
        _Errorr = [..Errorr];
    }
    public IEnumerator<Errorr> GetEnumerator()
    {
        return _Errorr.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static implicit operator Errors(Errorr[] Errors) => new (Errors);
    public static implicit operator Errors(Errorr errors) => new[] { errors };
}