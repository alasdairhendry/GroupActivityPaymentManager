using Domain.Interfaces;

namespace Domain.Models.Dtos.Objects;

public class QueryFilter
{
    public int Take { get; private set; }
    public int Offset { get; private set; }

    public string? SortOrder { get; private set; } 
    public bool Descending { get; private set; }

    private void SetDefaultValues()
    {
        Take = int.MaxValue;
        Offset = 0;
        SortOrder = null;
        Descending = false;
    }
    
    public QueryFilter()
    {
        SetDefaultValues();
    }

    public QueryFilter(int take)
    {
        SetDefaultValues();
        Take = take;
    }
    
    public QueryFilter(int take, int offset)
    {
        SetDefaultValues();
        Take = take;
        Offset = offset;
    }

    public QueryFilter SetSortOrder(string sortOrder, bool descending)
    {
        SortOrder = sortOrder;
        Descending = descending;
        return this;
    }
}

public class QueryFilterResponse<T> where T : class
{
    public QueryFilter Request { get; set; }

    public List<T> Items { get; set; } = [];

    public int Total { get; set; } = 0;
    public int Pages { get; set; } = 0;
    public bool HasMore { get; set; } = false;

    public QueryFilterResponse(QueryFilter request)
    {
        Request = request;
    }

    public void CloneValues<TEntity>(QueryFilterResponse<TEntity> toClone) where TEntity : class
    {
        this.Total = toClone.Total;
        this.Pages = toClone.Pages;
        this.HasMore = toClone.HasMore;
    }
}