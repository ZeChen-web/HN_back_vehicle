namespace HybirdFrameworkCore.Entity;

public class IPage<T>
{
    public int Total;

    public int PageNum;

    public int PageSize;

    public List<T>? Rows;

    public IPage(int total, QueryPageModel page, List<T>? rows)
    {
        Total = total;
        PageNum = page.PageNum;
        PageSize = page.PageSize;
        Rows = rows;
    }
}