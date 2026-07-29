    namespace BonkClient;

public class Util
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyz";
    private static int _seed;

    // todo test and simplify to https://github.com/unshiftio/yeast/blob/master/index.js
    public static string Yeast()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        string time = Base36(now);
        string counter = Base36(_seed++).PadLeft(2, '0');
        string random = Base36(value: Random.Shared.Next(46656)).PadLeft(3, '0');

        return time + counter + random;
    }

    private static string Base36(long value)
    {
        if (value == 0)
        {
            return "0";
        }

        string result = string.Empty;

        while (value > 0)
        {
            result = Alphabet[index: (int) (value % 36)] + result;
            value /= 36;
        }

        return result;
    }
}