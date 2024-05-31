namespace HybirdFrameworkCore.Utils;

public interface IEnum<TK, TV>
{
    public TK Key { get; set; }
    public TV Value { get; set; }

    public TV GetByKey(TK key);
}