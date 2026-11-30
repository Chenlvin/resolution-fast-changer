using System;

// 名称仅用于展示，显示模式参数与名称独立。
class Profile
{
    public string Name;
    public int W;
    public int H;
    public int Hz;

    public Profile(int w, int h, int hz, string name = null)
    {
        W = w;
        H = h;
        Hz = hz;
        Name = name;
    }

    public override string ToString()
    {
        string mode = W + " × " + H + "   /   " + Hz + " Hz";
        return string.IsNullOrWhiteSpace(Name) ? mode : Name + " · " + mode;
    }

    public string Serialize()
    {
        return W + "," + H + "," + Hz;
    }
}
