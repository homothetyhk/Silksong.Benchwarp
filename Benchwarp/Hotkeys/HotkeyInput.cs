namespace Benchwarp.Hotkeys;

public readonly record struct HotkeyInput(HotkeyType Type, int Num)
{
    public static HotkeyInput None { get; } = new(HotkeyType.None, 0);
    public bool IsNone => Type == HotkeyType.None;
    public bool IsLetter => Type == HotkeyType.Letter || Type == HotkeyType.ShiftLetter;
    public bool IsNum => Type == HotkeyType.Number;


    public char Letter => Type switch
    {
        HotkeyType.Letter => (char)('A' + Num),
        HotkeyType.ShiftLetter => (char)('A' + Num - 26),
        _ => throw new NotSupportedException(Type.ToString()),
    };

    public static string GetLetterLabel(int i)
    {
        switch (i)
        {
            case >= 0 and < 26:
                return ((char)('A' + i)).ToString();
            case >= 26 and < 52:
                return $"\u21e7{(char)('A' + i - 26)}"; // u21e7 (hollow arrow), u2b06 (thick arrow)
            default:
                LogError("Letter hotkeys have not been implemented for more than 52 columns.");
                return "?";
        }
    }
}
