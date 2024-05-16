namespace HybirdFrameworkCore.Entity;

public class QueryPageModel
{
    /// <summary>
    ///页码
    /// </summary>
    public int Page { get; set; } = 1;
    /// <summary>
    /// 页数
    /// </summary>
    public int PageSize { get; set; } = 10;
}